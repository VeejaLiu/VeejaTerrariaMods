"""Run with python3 tests/mining/run.py /path/to/tModLoader. No player or world is loaded."""
from pathlib import Path
import os, shutil, subprocess, sys, tempfile, time

here = Path(__file__).resolve().parent
game = Path(sys.argv[1]).resolve()
source = here.parents[1] / 'ModSources' / 'VeejaRobotAssistant'
with tempfile.TemporaryDirectory() as folder:
    root = Path(folder)
    project = root / 'ModSources' / source.name
    shutil.copytree(source, project, ignore=shutil.ignore_patterns('bin', 'obj', 'tools', 'docs'))
    # Include the read-only flight diagnostics in this isolated test assembly.
    diagnostics = project / 'Common/Navigation/GardenNavigator.Diagnostics.cs'
    diagnostics.write_text('#define VEEJA_DEV\n' + diagnostics.read_text())
    shutil.copy(here / 'MiningChecks.cs', project)
    shutil.copy(here.parent / "multiplayer" / "RobotUiChecks.cs", project)
    shutil.copy(here / "CoinChecks.cs", project)
    shutil.copy(here.parent / "navigation" / "FlightChecks.cs", project)
    shutil.copy(here.parent / "ui" / "WindowChecks.cs", project)
    shutil.copy(here.parent / "combat" / "CombatLootChecks.cs", project)
    shutil.copy(here.parent / "combat" / "PatrolChecks.cs", project)
    shutil.copy(here.parent / "combat" / "BannerChecks.cs", project)
    shutil.copy(here.parent / "garden" / "GardenChecks.cs", project)
    for check in (here.parent / "woodland").glob("*.cs"):
        shutil.copy(check, project)
    shutil.copy(here.parent / "multiplayer" / "WorkerChecks.cs", project)
    env = dict(os.environ, VEEJA_MINING_CHECK='1')
    if sys.platform == 'darwin':
        native = game / 'Libraries/Native/OSX'
        (root / 'libFNA3D.dylib').symlink_to(native / 'libFNA3D.0.dylib')
        env['DYLD_LIBRARY_PATH'] = os.pathsep.join((str(root), str(native)))
    cmd = ['dotnet', str(game / 'tModLoader.dll'), '-tmlsavedirectory', str(root), '-modpath', str(root / 'Mods')]
    result = subprocess.run(cmd + ['-build', str(project)], cwd=game, env=env, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, timeout=90)
    if result.returncode:
        sys.exit('\n'.join(line for line in result.stdout.splitlines() if 'warning CS' not in line)[-1500:])
    if len(sys.argv) > 2:
        import json
        packages = [Path(path) for path in sys.argv[2:]]
        for package in packages:
            shutil.copy(package, root / 'Mods' / package.name)
        (root / 'Mods/enabled.json').write_text(json.dumps([source.name] + [p.stem for p in packages]))
    log = root / 'server.txt'
    with log.open('w') as out, subprocess.Popen(cmd + ['-server', '-nosteam'], cwd=game, env=env, stdin=subprocess.PIPE,
                                               stdout=out, stderr=subprocess.STDOUT) as proc:
        try:
            for _ in range(180):
                text = log.read_text(errors='replace')
                if 'MINING-CHECK ' in text or 'An error occurred while loading' in text or proc.poll() is not None: break
                time.sleep(0.25)
        finally:
            if proc.poll() is None: proc.kill()
    if 'MINING-CHECK PASS' in text:
        print('\n'.join(line for line in text.splitlines()
                        if line.startswith(('checked ', 'GROVE ', 'MINING-CHECK '))))
    else:
        print(text[-3500:])
    if 'MINING-CHECK PASS' not in text: sys.exit(1)
