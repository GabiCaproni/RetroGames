// Anterior, números e Próxima. Só recebe dados por props:
// quem decide o que fazer ao trocar de página é o pai (aoMudar).
const NUMEROS_VISIVEIS = 5

function Paginacao({ paginaAtual, totalPaginas, aoMudar }) {
  // Com uma página só (ou nenhuma), não há o que paginar.
  if (totalPaginas <= 1) {
    return null
  }

  // Janela de até 5 números em volta da página atual.
  let inicio = Math.max(1, paginaAtual - Math.floor(NUMEROS_VISIVEIS / 2))
  const fim = Math.min(totalPaginas, inicio + NUMEROS_VISIVEIS - 1)
  inicio = Math.max(1, fim - NUMEROS_VISIVEIS + 1)

  const numeros = []
  for (let numero = inicio; numero <= fim; numero++) {
    numeros.push(numero)
  }

  return (
    <nav aria-label="Paginação do catálogo">
      <ul className="pagination justify-content-center flex-wrap mb-0">
        <li className={`page-item ${paginaAtual === 1 ? 'disabled' : ''}`}>
          <button
            type="button"
            className="page-link"
            disabled={paginaAtual === 1}
            onClick={() => aoMudar(paginaAtual - 1)}
          >
            Anterior
          </button>
        </li>

        {numeros.map((numero) => (
          <li
            key={numero}
            className={`page-item ${numero === paginaAtual ? 'active' : ''}`}
          >
            <button
              type="button"
              className="page-link"
              aria-current={numero === paginaAtual ? 'page' : undefined}
              onClick={() => aoMudar(numero)}
            >
              {numero}
            </button>
          </li>
        ))}

        <li
          className={`page-item ${paginaAtual === totalPaginas ? 'disabled' : ''}`}
        >
          <button
            type="button"
            className="page-link"
            disabled={paginaAtual === totalPaginas}
            onClick={() => aoMudar(paginaAtual + 1)}
          >
            Próxima
          </button>
        </li>
      </ul>
    </nav>
  )
}

export default Paginacao