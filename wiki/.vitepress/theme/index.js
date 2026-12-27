import RobotDemo from './RobotDemo.vue'
import Workbench from './Workbench.vue'
import ReleaseBadge from './ReleaseBadge.vue'
import DefaultTheme from 'vitepress/theme'
import '@fontsource/jersey-10/latin-400.css'
import './style.css'
import Home from './Home.vue'
import WorkshopReport from './WorkshopReport.vue'

export default {
  extends: DefaultTheme,
  enhanceApp({app}) {
    app.component('RobotDemo', RobotDemo)
      .component('WikiHome', Home)
      .component('WorkshopReport', WorkshopReport)
      .component('Workbench', Workbench)
      .component('ReleaseBadge', ReleaseBadge)
  }
}
