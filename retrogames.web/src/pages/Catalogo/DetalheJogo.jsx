import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { jogoApi } from '../../api/servicos.js'
import { obterMensagemErro } from '../../api/erros.js'
import { formatarPreco } from '../../api/formato.js'
import { Carregando, MensagemErro } from '../../components/MensagensEstado.jsx'

function DetalheJogo() {
  // O número vem do endereço: /jogos/:id
  const { id } = useParams()

  // /jogos/abc não é um número: nem chama a API.
  const idValido = /^\d+$/.test(id)

  const [tentativa, setTentativa] = useState(0)
  const chave = `${id}|${tentativa}`

  // A resposta guarda a chave que a gerou. Se for diferente da atual,
  // ainda estamos carregando (mesmo padrão do Catalogo).
  const [resposta, setResposta] = useState({ chave: null, jogo: null, erro: null })

  useEffect(() => {
    if (!idValido) {
      return
    }

    let cancelado = false

    jogoApi
      .buscarPorId(id)
      .then((jogo) => {
        if (!cancelado) setResposta({ chave, jogo, erro: null })
      })
      .catch((erro) => {
        // No 404 (código 103), obterMensagemErro devolve o errorMessage
        // do envelope: "Jogo não encontrado."
        if (!cancelado) {
          setResposta({ chave, jogo: null, erro: obterMensagemErro(erro) })
        }
      })

    return () => {
      cancelado = true
    }
  }, [chave, id, idValido])

  let conteudo

  if (!idValido) {
    conteudo = <MensagemErro mensagem="Jogo não encontrado." />
  } else if (resposta.chave !== chave) {
    conteudo = <Carregando texto="Carregando jogo..." />
  } else if (resposta.erro) {
    conteudo = (
      <MensagemErro
        mensagem={resposta.erro}
        aoTentarNovamente={() => setTentativa((n) => n + 1)}
      />
    )
  } else {
    const jogo = resposta.jogo
    const esgotado = jogo.estoque === 0

    conteudo = (
      <article className="card">
        <div className="card-body">
          <div className="d-flex flex-wrap gap-2 mb-2">
            <span className="badge text-bg-dark">{jogo.nomePlataforma}</span>
            {esgotado && <span className="badge text-bg-danger">Esgotado</span>}
          </div>

          <h1 className="h3 card-title">{jogo.nome}</h1>

          <p className="text-muted mb-2">
            {jogo.ano} · {jogo.descricaoCondicao}
          </p>

          <div className="d-flex flex-wrap gap-1 mb-3">
            {jogo.generos.map((genero) => (
              <span key={genero.id} className="badge text-bg-light border">
                {genero.nome}
              </span>
            ))}
          </div>

          {/* A descrição é opcional: sem ela, o bloco não aparece. */}
          {jogo.descricao && <p className="card-text">{jogo.descricao}</p>}

          <p className="fs-4 fw-bold mb-1">{formatarPreco(jogo.preco)}</p>

          <p className="text-muted mb-0">
            {esgotado
              ? 'Sem estoque no momento.'
              : `${jogo.estoque} ${jogo.estoque === 1 ? 'unidade' : 'unidades'} em estoque`}
          </p>
        </div>
      </article>
    )
  }

  return (
    <>
      <Link to="/" className="d-inline-block mb-3">
        ← Voltar ao catálogo
      </Link>

      {conteudo}
    </>
  )
}

export default DetalheJogo