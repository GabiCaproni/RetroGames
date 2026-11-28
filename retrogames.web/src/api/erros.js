// Transforma uma falha de chamada à API em uma mensagem para o usuário.
export function obterMensagemErro(erro) {
  // A API sempre responde com o envelope { responseCode, data, errorMessage }.
  const mensagem = erro?.response?.data?.errorMessage

  if (typeof mensagem === 'string' && mensagem) {
    return mensagem
  }

  // Sem resposta (rede caiu) ou resposta sem envelope.
  // Com a API parada, o proxy do Vite responde 500 com o corpo vazio:
  // para o usuário, é o mesmo caso de não conseguir falar com o servidor.
  return 'Não foi possível conectar ao servidor.'
}