<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import BilleteraWidget from '@/components/BilleteraWidget.vue'

const router = useRouter()
const datosApi = ref(null)
const error = ref(null)
const tipo_cripto = ref('https://criptoya.com/api/PAXG/ARS/0.1')

const obtenerDatos = async () => {
  try {
    const respuesta = await fetch(tipo_cripto.value)
    if (!respuesta.ok) throw new Error(`Error HTTP ${respuesta.status}`)
    datosApi.value = await respuesta.json()
  } catch (err) {
    error.value = err.message || 'Error al cargar datos'
  }
}

onMounted(() => {
  obtenerDatos()
})

const irAHistorial = () => router.push('/Historial')
const irAComprar = () => router.push('/Comprar')
const irAVender = () => router.push('/Vender')
</script>

<template>
  <div class="container">
    <BilleteraWidget />

    <div class="zona-tabla">
      <div v-if="error" class="error">{{ error }}</div>
      <div v-else-if="!datosApi">Cargando datos...</div>
      <table v-else>
        <thead>
          <tr>
            <th>Exchange</th>
            <th>Precio venta (ask)</th>
            <th>Precio compra (bid)</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="[nombre, datos] in Object.entries(datosApi)" :key="nombre">
            <td>{{ nombre }}</td>
            <td>{{ datos.ask }}</td>
            <td>{{ datos.bid }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="zona-controles">
      <select v-model="tipo_cripto" @change="obtenerDatos">
        <option value="https://criptoya.com/api/PAXG/ARS/0.1">PaxGold</option>
        <option value="https://criptoya.com/api/LINK/ARS/0.1">Chainlink</option>
        <option value="https://criptoya.com/api/XRP/ARS/0.1">Ripple</option>
      </select>
      <button @click="irAComprar">Comprar</button>
      <button @click="irAVender">Vender</button>
      <button @click="irAHistorial">Historial</button>
    </div>
  </div>
</template>

<style scoped>
.container {
  display: flex;
  flex-direction: column;
  height: 100vh;
  padding: 1rem;
  box-sizing: border-box;
}

.zona-tabla {
  flex: 1;
  overflow-y: auto;
  margin-bottom: 1rem;
}

.zona-controles {
  flex-shrink: 0;
  display: flex;
  gap: 0.5rem;
  align-items: center;
  padding-top: 0.75rem;
  border-top: 1px solid #e5e7eb;
}

table {
  width: 100%;
  border-collapse: collapse;
}

th, td {
  text-align: left;
  padding: 10px 14px;
  border-bottom: 1px solid #e5e7eb;
}

th {
  font-size: 13px;
  color: #6b7280;
  text-transform: uppercase;
}
</style>