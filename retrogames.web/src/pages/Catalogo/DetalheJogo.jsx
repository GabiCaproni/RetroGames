import { useParams } from 'react-router-dom'

function DetalheJogo() {
  // O número vem do endereço: /jogos/:id
  const { id } = useParams()

  return <h1>Detalhe do jogo {id}</h1>
}

export default DetalheJogo