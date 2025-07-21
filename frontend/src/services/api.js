// src/services/api.js
import axios from 'axios'

const api = axios.create({
  baseURL: 'https://ps-chat-bot.onrender.com/api', // เปลี่ยนตาม URL จริงของคุณ
  headers: {
    'Content-Type': 'application/json'
  }
})

export default api
