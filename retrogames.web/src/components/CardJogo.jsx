import { Link } from 'react-router-dom'
import { formatarPreco } from '../api/formato.js'

// Cartão de um jogo da listagem. Só recebe dados por props:
// não busca nada na API e não conhece a URL.
function CardJogo({ jogo }) {
  const esgotado = jogo.estoque === 0

  return (
    <div className="card h-100">
      <div className="card-body d-flex flex-column">
        <div className="d-flex justify-content-between align-items-start gap-2 mb-2">
          <span className="badge text-bg-dark">{jogo.nomePlataforma}</span>
          {esgotado && <span className="badge text-bg-danger">Esgotado</span>}
        </div>

        <h2 className="card-title h5">{jogo.nome}</h2>

        <p className="card-text text-muted small mb-2">
          {jogo.ano} · {jogo.descricaoCondicao}
        </p>

        <div className="d-flex flex-wrap gap-1 mb-3">
          {jogo.generos.map((genero) => (
            <span key={genero} className="badge text-bg-light border">
              {genero}
            </span>
          ))}
        </div>

        {/* mt-auto empurra preço e botão para o fim, alinhando os cartões. */}
        <p className="fs-5 fw-bold mt-auto mb-2">{formatarPreco(jogo.preco)}</p>

        <Link to={`/jogos/${jogo.id}`} className="btn btn-primary btn-sm">
          Ver detalhes
        </Link>
      </div>
    </div>
  )
}

export default CardJogo