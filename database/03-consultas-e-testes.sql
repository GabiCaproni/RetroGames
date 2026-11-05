USE retrogames;



-- 1. Catálogo: jogos ativos, com plataforma e condição
SELECT
    j.co_seq_jogo,
    j.no_jogo,
    p.no_plataforma,
    c.ds_condicao_jogo,
    j.nu_ano_lancamento,
    j.vl_preco,
    j.qt_estoque
FROM tb_jogo j
INNER JOIN tb_plataforma p
    ON j.co_plataforma = p.co_seq_plataforma
INNER JOIN tb_condicao_jogo c
    ON j.co_condicao_jogo = c.co_condicao_jogo
WHERE j.st_ativo = TRUE
ORDER BY j.no_jogo;


-- 2. Gêneros de um jogo informado
-- Exemplo: jogo com código 5 (Super Mario Bros.)
SELECT
    j.no_jogo,
    g.no_genero
FROM tb_jogo j
INNER JOIN tb_jogo_genero jg
    ON j.co_seq_jogo = jg.co_jogo
INNER JOIN tb_genero g
    ON jg.co_genero = g.co_seq_genero
WHERE j.co_seq_jogo = 5
ORDER BY g.no_genero;


-- 3. Jogos de um gênero informado
-- Exemplo: gênero com código 3 (Plataforma)
SELECT
    g.no_genero,
    j.no_jogo,
    j.nu_ano_lancamento
FROM tb_genero g
INNER JOIN tb_jogo_genero jg
    ON g.co_seq_genero = jg.co_genero
INNER JOIN tb_jogo j
    ON jg.co_jogo = j.co_seq_jogo
WHERE g.co_seq_genero = 3
ORDER BY j.no_jogo;


-- 4. Quantidade de jogos por plataforma,
-- incluindo plataformas que não possuem jogos
SELECT
    p.no_plataforma,
    COUNT(j.co_seq_jogo) AS quantidade_jogos
FROM tb_plataforma p
LEFT JOIN tb_jogo j
    ON p.co_seq_plataforma = j.co_plataforma
GROUP BY p.co_seq_plataforma, p.no_plataforma
ORDER BY p.no_plataforma;


-- 5. Busca por parte do nome do jogo, com paginação
-- Exemplo: procurar jogos que contenham "Mario"
-- Página 1: LIMIT 5 OFFSET 0
SELECT
    co_seq_jogo,
    no_jogo,
    nu_ano_lancamento
FROM tb_jogo
WHERE no_jogo LIKE '%Mario%'
ORDER BY no_jogo
LIMIT 5 OFFSET 0;

#teste3
INSERT INTO tb_jogo
    (no_jogo, ds_jogo, nu_ano_lancamento, vl_preco,
     qt_estoque, st_ativo, dt_cadastro,
     co_plataforma, co_condicao_jogo)
VALUES
    ('Teste Plataforma Inexistente', 'Teste de integridade',
     2000, 50.00, 1, TRUE, UTC_TIMESTAMP(), 999999, 1);
     

INSERT INTO tb_plataforma
    (no_plataforma, no_fabricante, nu_ano_lancamento)
VALUES
    ('Atari 2600', 'Atari', 1977);

DELETE FROM tb_plataforma WHERE co_seq_plataforma = 1;

INSERT INTO tb_jogo
    (no_jogo, ds_jogo, nu_ano_lancamento, vl_preco,
     qt_estoque, st_ativo, dt_cadastro,
     co_plataforma, co_condicao_jogo)
VALUES
    (NULL, 'Teste de campo obrigatório',
     2000, 50.00, 1, TRUE, UTC_TIMESTAMP(), 1, 1);


INSERT INTO tb_jogo
    (no_jogo, ds_jogo, nu_ano_lancamento, vl_preco,
     qt_estoque, st_ativo, dt_cadastro,
     co_plataforma, co_condicao_jogo)
VALUES
    ('Teste Preco Zero', 'Teste de preço igual a zero',
     2000, 0.00, 1, TRUE, UTC_TIMESTAMP(), 1, 1);

DELETE FROM tb_jogo WHERE no_jogo = 'Teste Preco Zero';

SELECT * FROM tb_jogo WHERE no_jogo = 'Teste Preco Zero';