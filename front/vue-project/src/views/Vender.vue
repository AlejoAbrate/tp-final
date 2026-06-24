<template>
  <div class="vender">
    <BilleteraWidget ref="widgetRef" />
    <div class="container">
      <div class="zona-tabla">
        <div v-if="error" class="error">{{ error }}</div>
        <div v-else-if="!datosApi">Cargando datos...</div>
        <table v-else>
          <thead>
            <tr>
              <th>Exchange</th>
              <th>Precio venta (ask)</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="[nombre, datos] in Object.entries(datosApi)" :key="nombre">
              <td>{{ nombre }}</td>
              <td>{{ datos.ask }}</td>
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
        <select v-model="Exchange_Seleccionado">
          <option v-for="exchange in Object.keys(datosApi || {})" :key="exchange" :value="exchange">
            {{ exchange }}
          </option>
        </select>
        <input min="0" placeholder="Cantidad a vender" v-model="cantidad_vender" />
        <button @click="HacerVenta">Vender</button>
        <button @click="volver">Volver</button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router'
import { ref, onMounted } from 'vue'
import api from '@/Services/api.js'
import BilleteraWidget from '@/components/BilleteraWidget.vue'

const router = useRouter()
const widgetRef = ref(null)
const datosApi = ref(null)
const error = ref(null)
const tipo_cripto = ref('https://criptoya.com/api/PAXG/ARS/0.1')
const Exchange_Seleccionado = ref('')
const cantidad_vender = ref('')

const obtenerDatos = async () => {
  try {
    const respuesta = await fetch(tipo_cripto.value)
    datosApi.value = await respuesta.json()
  } catch (err) {
    error.value = err.message || 'Error al cargar datos'
  }
}

const HacerVenta = async () => {
    if (!Exchange_Seleccionado.value) {
        alert('Seleccione un exchange')
        return
    }
    if (!cantidad_vender.value || isNaN(cantidad_vender.value) || cantidad_vender.value <= 0) {
        alert('Ingrese una cantidad válida para vender')
        return
    }

    try {
        const criptomoneda = tipo_cripto.value.split('/api/')[1].split('/')[0]
        await api.post('/transacciones/venta', {
            Cripto: criptomoneda,
            Exchange: Exchange_Seleccionado.value,
            Cantidad: parseFloat(cantidad_vender.value)
        })
        alert('Venta exitosa!')
        cantidad_vender.value = ''
        await widgetRef.value.obtenerBilletera()
    } catch (err) {
        alert('Error en la venta: ' + (err.response?.data || err.message))
    }
}

onMounted(() => {
  obtenerDatos()
})

const volver = () => {
  router.push('/')
}
</script>

<style scoped>
.vender {
  padding: 20px;
}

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