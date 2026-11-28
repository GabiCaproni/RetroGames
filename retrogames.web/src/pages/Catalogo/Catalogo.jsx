import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { generoApi, jogoApi, plataformaApi } from '../../api/servicos.js'
import { obterMensagemErro } from '../../api/erros.js'
import CardJogo from '../../components/CardJogo.jsx'
import Paginacao from '../../components/Paginacao.jsx'
import {
  Carregando,
  EstadoVazio,
  MensagemErro,
} from '../../components/MensagensEstado.jsx'

const JOGOS_POR_PAGINA = 12

function Catalogo() {
  // Os filtros moram na URL: ?busca=mario&idPlataforma=2&pagina=2
  const [searchParams, setSearchParams] = useSearchParams()

  const busca = searchParams.get('busca') ?? ''
  const idPlataforma = searchParams.get('idPlataforma') ?? ''
  const idGenero = searchParams.get('idGenero') ?? ''
  // Se a URL trouxer lixo (?pagina=abc ou 0), cai na página 1.
  const paginaUrl = Number.parseInt(searchParams.get('pagina'), 10)
  const pagina = paginaUrl >= 1 ? paginaUrl : 1

  // ---------- Listas de plataformas e gêneros: carregam uma vez ----------
  const [filtros, setFiltros] = useState({
    plataformas: [],
    generos: [],
    erro: null,
  })
  const [tentativaFiltros, setTentativaFiltros] = useState(0)

  useEffect(() => {
    let cancelado = false

    Promise.all([plataformaApi.listar(), generoApi.listar()])
      .then(([plataformas, generos]) => {
        if (!cancelado) setFiltros({ plataformas, generos, erro: null })
      })
      .catch((erro) => {
        if (!cancelado) {
          setFiltros({
            plataformas: [],
            generos: [],
            erro: obterMensagemErro(erro),
          })
        }
      })

    // Se o componente sair da tela antes da resposta, ignora o resultado.
    return () => {
      cancelado = true
    }
  }, [tentativaFiltros])

  // ---------- Jogos: recarregam sempre que um filtro da URL muda ----------
  // A resposta guarda a "chave" dos filtros que a geraram.
  // Se a chave da resposta é diferente da chave atual, ainda estamos
  // carregando. Assim não precisamos de um useState só para "carregando".
  const [tentativaJogos, setTentativaJogos] = useState(0)
  const chave = [busca, idPlataforma, idGenero, pagina, tentativaJogos].join('|')
  const [resposta, setResposta] = useState({ chave: null, dados: null, erro: null })

  useEffect(() => {
    let cancelado = false

    jogoApi
      .listar({
        // '' vira undefined: o Axios não envia o parâmetro.
        busca: busca || undefined,
        idPlataforma: idPlataforma || undefined,
        idGenero: idGenero || undefined,
        pagina,
        tamanhoPagina: JOGOS_POR_PAGINA,
        // incluirInativos nunca é enviado: o catálogo público só mostra jogos ativos.
      })
      .then((dados) => {
        if (!cancelado) setResposta({ chave, dados, erro: null })
      })
      .catch((erro) => {
        if (!cancelado) {
          setResposta({ chave, dados: null, erro: obterMensagemErro(erro) })
        }
      })

    return () => {
      cancelado = true
    }
  }, [chave, busca, idPlataforma, idGenero, pagina])

  const carregando = resposta.chave !== chave

  // ---------- Alterações de filtro: gravam na URL ----------
  // setSearchParams cria uma entrada no histórico, por isso o Voltar funciona.
  function atualizarFiltro(nome, valor) {
    const novos = new URLSearchParams(searchParams)

    if (valor) {
      novos.set(nome, valor)
    } else {
      novos.delete(nome)
    }

    // Trocar um filtro volta para a página 1.
    novos.delete('pagina')
    setSearchParams(novos)
  }

  function irParaPagina(numero) {
    const novos = new URLSearchParams(searchParams)

    if (numero === 1) {
      novos.delete('pagina')
    } else {
      novos.set('pagina', numero)
    }

    setSearchParams(novos)
  }

  function enviarBusca(evento) {
    evento.preventDefault()
    const texto = new FormData(evento.currentTarget).get('busca').trim()
    atualizarFiltro('busca', texto)
  }

  const temFiltro = busca || idPlataforma || idGenero

  // ---------- Conteúdo: carregando, erro ou vazio ----------
  let conteudo

  if (carregando) {
    conteudo = <Carregando texto="Carregando jogos..." />
  } else if (resposta.erro) {
    conteudo = (
      <MensagemErro
        mensagem={resposta.erro}
        aoTentarNovamente={() => setTentativaJogos((n) => n + 1)}
      />
    )
  } else if (resposta.dados.itens.length === 0) {
    conteudo = (
      <EstadoVazio mensagem="Nenhum jogo encontrado para esses filtros." />
    )
  } else {
    const { itens, totalItens, totalPaginas } = resposta.dados

    conteudo = (
      <>
        <p className="text-muted small">
          {totalItens} {totalItens === 1 ? 'jogo encontrado' : 'jogos encontrados'}
        </p>

        <div className="row row-cols-1 row-cols-sm-2 row-cols-lg-3 row-cols-xl-4 g-3 mb-4">
          {itens.map((jogo) => (
            <div className="col" key={jogo.id}>
              <CardJogo jogo={jogo} />
            </div>
          ))}
        </div>

        <Paginacao
          paginaAtual={pagina}
          totalPaginas={totalPaginas}
          aoMudar={irParaPagina}
        />
      </>
    )
  }

  return (
    <>
      <h1 className="h3 mb-3">Catálogo</h1>

      {filtros.erro && (
        <MensagemErro
          mensagem={filtros.erro}
          aoTentarNovamente={() => setTentativaFiltros((n) => n + 1)}
        />
      )}

      <div className="catalogo-filtros row g-2 mb-4">
        {/* key={busca}: ao apertar Voltar, o campo é recriado com o valor da URL. */}
        <form className="col-12 col-md-6 col-lg-4" onSubmit={enviarBusca} key={busca}>
          <div className="input-group">
            <input
              type="search"
              name="busca"
              className="form-control"
              placeholder="Buscar por nome"
              aria-label="Buscar por nome"
              defaultValue={busca}
            />
            <button type="submit" className="btn btn-primary">
              Buscar
            </button>
          </div>
        </form>

        <div className="col-6 col-md-3 col-lg-3">
          <select
            className="form-select"
            aria-label="Filtrar por plataforma"
            value={idPlataforma}
            onChange={(e) => atualizarFiltro('idPlataforma', e.target.value)}
          >
            <option value="">Todas as plataformas</option>
            {filtros.plataformas.map((plataforma) => (
              <option key={plataforma.id} value={plataforma.id}>
                {plataforma.nome}
              </option>
            ))}
          </select>
        </div>

        <div className="col-6 col-md-3 col-lg-3">
          <select
            className="form-select"
            aria-label="Filtrar por gênero"
            value={idGenero}
            onChange={(e) => atualizarFiltro('idGenero', e.target.value)}
          >
            <option value="">Todos os gêneros</option>
            {filtros.generos.map((genero) => (
              <option key={genero.id} value={genero.id}>
                {genero.nome}
              </option>
            ))}
          </select>
        </div>

        {temFiltro && (
          <div className="col-12 col-lg-2">
            <button
              type="button"
              className="btn btn-outline-primary w-100"
              onClick={() => setSearchParams({})}
            >
              Limpar filtros
            </button>
          </div>
        )}
      </div>

      {conteudo}
    </>
  )
}

export default Catalogo