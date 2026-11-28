import api from './api'

// Faz um GET e devolve só o conteúdo do envelope:
// a API responde { responseCode, data, errorMessage }, e o Axios
// entrega isso em resposta.data. O que interessa está em resposta.data.data.
async function ler(url, params) {
  const resposta = await api.get(url, { params })
  return resposta.data.data
}

export const jogoApi = {
  // filtros: { busca, idPlataforma, idGenero, pagina, tamanhoPagina }
  // O Axios não envia os filtros que forem undefined.
  // Devolve { itens, pagina, tamanhoPagina, totalItens, totalPaginas }.
  listar: (filtros = {}) => ler('/Jogo', filtros),

  buscarPorId: (id) => ler(`/Jogo/${id}`),
}

export const plataformaApi = {
  listar: () => ler('/Plataforma'),
}

export const generoApi = {
  listar: () => ler('/Genero'),
}

export const condicaoJogoApi = {
  listar: () => ler('/CondicaoJogo'),
}