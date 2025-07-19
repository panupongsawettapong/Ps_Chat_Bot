import { createApp } from "vue";
import App from "./App.vue";
import store from "./store";
import router from "./router";
import "./assets/css/nucleo-icons.css";
import "./assets/css/nucleo-svg.css";


import 'bootstrap/dist/css/bootstrap.css';
import 'bootstrap';


import 'bootstrap-vue-next/dist/bootstrap-vue-next.css';
import BootstrapVueNext from 'bootstrap-vue-next';

import ArgonDashboard from "./argon-dashboard";



const appInstance = createApp(App);
appInstance.use(store);
appInstance.use(router);
appInstance.use(BootstrapVueNext);
appInstance.use(ArgonDashboard);
appInstance.mount("#app");
