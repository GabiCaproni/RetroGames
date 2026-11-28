// Toda tela que busca dados trata três estados: carregando, erro e vazio.

export function Carregando({ texto = 'Carregando...' }) {
  return (
    <div
      className="d-flex justify-content-center align-items-center gap-2 py-5"
      role="status"
    >
      <div className="spinner-border spinner-border-sm" aria-hidden="true"></div>
      <span>{texto}</span>
    </div>
  )
}

export function MensagemErro({ mensagem, aoTentarNovamente }) {
  return (
    <div
      className="alert alert-danger d-flex flex-wrap justify-content-between align-items-center gap-2"
      role="alert"
    >
      <span>{mensagem}</span>

      {aoTentarNovamente && (
        <button
          type="button"
          className="btn btn-outline-danger btn-sm"
          onClick={aoTentarNovamente}
        >
          Tentar novamente
        </button>
      )}
    </div>
  )
}

export function EstadoVazio({ mensagem = 'Nenhum item encontrado.' }) {
  return <div className="text-center text-muted py-5">{mensagem}</div>
}