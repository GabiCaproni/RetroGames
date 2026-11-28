import axios from 'axios'

// Única instância do Axios do projeto: nenhum componente importa o Axios.
// baseURL '/api' passa pelo proxy do Vite e chega na API .NET.
// withCredentials faz o navegador enviar o cookie de sessão junto.
const api = axios.create({
  baseURL: '/api',
  withCredentials: true,
})

export default api