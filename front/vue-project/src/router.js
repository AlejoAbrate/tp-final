import { createRouter, createWebHistory } from 'vue-router'
import Inicio from './views/Inicio.vue'
import Historial from './views/Historial.vue'
import Comprar from './views/Comprar.vue'
import Vender from './views/Vender.vue'

const routes = [
  { path: '/', component: Inicio, name: 'Inicio' },
  { path: '/Historial', component: Historial, name: 'Historial' },
  { path: '/Comprar', component: Comprar, name: 'Comprar' },
  { path: '/Vender', component: Vender, name: 'Vender' }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
