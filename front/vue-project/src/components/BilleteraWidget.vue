<script setup>
import { ref, onMounted } from 'vue'
import api from '@/Services/api.js'

const billetera = ref(null)

const obtenerBilletera = async () => {
  try {
    const respuesta = await api.get('/transacciones/Billetera')
    billetera.value = respuesta.data
  } catch (err) {
    console.error('Error al cargar billetera:', err)
  }
}

onMounted(() => {
  obtenerBilletera()
})


defineExpose({ obtenerBilletera })
</script>

<template>
  <div class="billetera-widget" v-if="billetera">
    <div class="widget-titulo">Mi Billetera</div>
    <div class="widget-criptos">
      <div class="widget-fila" v-for="item in billetera.criptos" :key="item.cripto">
        <span class="widget-cripto">{{ item.cripto }}</span>
        <span class="widget-cantidad">{{ item.cantidad }}</span>
      </div>
    </div>
    <div class="widget-total">
      <span>Total ARS</span>
      <strong>$ {{ billetera.total.toLocaleString('es-AR', { minimumFractionDigits: 2 }) }}</strong>
    </div>
  </div>
  <div class="billetera-widget" v-else>
    <div class="widget-titulo">Mi Billetera</div>
    <div class="widget-cargando">Cargando...</div>
  </div>
</template>

<style scoped>
.billetera-widget {
  position: fixed;
  top: 1rem;
  right: 1rem;
  background: rgb(34, 20, 20);
  border: 1px solid #e5e7eb;
  border-radius: 12px;
  padding: 1rem;
  min-width: 200px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  z-index: 50;
}

.widget-titulo {
  font-size: 13px;
  font-weight: 500;
  color: #6b7280;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  margin-bottom: 0.75rem;
}

.widget-criptos {
  display: flex;
  flex-direction: column;
  gap: 0.4rem;
  margin-bottom: 0.75rem;
}

.widget-fila {
  display: flex;
  justify-content: space-between;
  font-size: 14px;
}

.widget-cripto {
  font-weight: 500;
}

.widget-cantidad {
  color: #6b7280;
}

.widget-total {
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-top: 1px solid #e5e7eb;
  padding-top: 0.75rem;
  font-size: 13px;
  color: #c9ced8;
}

.widget-total strong {
  font-size: 15px;
  color: #a0a4ac;
}

.widget-cargando {
  font-size: 13px;
  color: #9ca3af;
}
</style>