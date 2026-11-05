USE retrogames;

-- 1. Condições dos jogos
INSERT INTO tb_condicao_jogo
    (co_condicao_jogo, ds_condicao_jogo)
VALUES
    (1, 'Novo'),
    (2, 'Usado'),
    (3, 'Recondicionado');


-- 2. Perfis
INSERT INTO tb_perfil
    (co_perfil, ds_perfil)
VALUES
    (1, 'Administrador'),
    (2, 'Cliente');


-- 3. Plataformas
INSERT INTO tb_plataforma
    (co_seq_plataforma, no_plataforma, no_fabricante, nu_ano_lancamento)
VALUES
    (1, 'Atari 2600', 'Atari', 1977),
    (2, 'Nintendo Entertainment System (NES)', 'Nintendo', 1983),
    (3, 'Super Nintendo (SNES)', 'Nintendo', 1990),
    (4, 'Mega Drive', 'Sega', 1988),
    (5, 'PlayStation', 'Sony', 1994),
    (6, 'Game Boy', 'Nintendo', 1989);


-- 4. Gêneros
INSERT INTO tb_genero
    (co_seq_genero, no_genero)
VALUES
    (1, 'Ação'),
    (2, 'Aventura'),
    (3, 'Plataforma'),
    (4, 'RPG'),
    (5, 'Luta'),
    (6, 'Esporte'),
    (7, 'Tiro'),
    (8, 'Puzzle');


-- 5. Jogos
INSERT INTO tb_jogo
    (co_seq_jogo, no_jogo, ds_jogo, nu_ano_lancamento,
     vl_preco, qt_estoque, st_ativo, dt_cadastro,
     co_plataforma, co_condicao_jogo)
VALUES
    (1, 'Pac-Man', 'Jogo clássico de labirinto.', 1980,
     120.00, 5, TRUE, UTC_TIMESTAMP(), 1, 2),

    (2, 'Space Invaders', 'Jogo clássico de tiro espacial.', 1978,
     100.00, 3, TRUE, UTC_TIMESTAMP(), 1, 2),

    (3, 'Pitfall!', 'Aventura em que o jogador explora uma floresta.', 1982,
     150.00, 2, TRUE, UTC_TIMESTAMP(), 1, 3),

    (4, 'Adventure', 'Jogo de aventura e exploração.', 1979,
     90.00, 0, TRUE, UTC_TIMESTAMP(), 1, 2),

    (5, 'Super Mario Bros.', 'Clássico jogo de plataforma da Nintendo.', 1985,
     180.00, 8, TRUE, UTC_TIMESTAMP(), 2, 2),

    (6, 'The Legend of Zelda', 'Aventura de exploração e fantasia.', 1986,
     220.00, 4, TRUE, UTC_TIMESTAMP(), 2, 2),

    (7, 'Metroid', 'Aventura de ação e exploração espacial.', 1986,
     190.00, 3, TRUE, UTC_TIMESTAMP(), 2, 3),

    (8, 'Mega Man 2', 'Jogo de ação e plataforma.', 1988,
     170.00, 6, TRUE, UTC_TIMESTAMP(), 2, 2),

    (9, 'Super Mario World', 'Aventura de plataforma com Mario.', 1990,
     200.00, 7, TRUE, UTC_TIMESTAMP(), 3, 2),

    (10, 'The Legend of Zelda: A Link to the Past', 'Aventura de fantasia e exploração.', 1991,
     250.00, 4, TRUE, UTC_TIMESTAMP(), 3, 2),

    (11, 'Donkey Kong Country', 'Jogo de plataforma com Donkey Kong.', 1994,
     210.00, 5, TRUE, UTC_TIMESTAMP(), 3, 3),

    (12, 'Street Fighter II', 'Jogo clássico de luta.', 1991,
     180.00, 3, TRUE, UTC_TIMESTAMP(), 3, 2),

    (13, 'Sonic the Hedgehog', 'Jogo de plataforma protagonizado por Sonic.', 1991,
     160.00, 6, TRUE, UTC_TIMESTAMP(), 4, 2),

    (14, 'Streets of Rage 2', 'Jogo de ação e combate.', 1992,
     190.00, 4, TRUE, UTC_TIMESTAMP(), 4, 2),

    (15, 'Golden Axe', 'Jogo de ação e fantasia.', 1989,
     150.00, 2, TRUE, UTC_TIMESTAMP(), 4, 3),

    (16, 'Mortal Kombat', 'Jogo de luta com combates entre personagens.', 1992,
     170.00, 3, FALSE, UTC_TIMESTAMP(), 4, 2),

    (17, 'Crash Bandicoot', 'Jogo de plataforma e aventura.', 1996,
     230.00, 5, TRUE, UTC_TIMESTAMP(), 5, 2),

    (18, 'Final Fantasy VII', 'RPG ambientado em um mundo de fantasia e ficção científica.', 1997,
     280.00, 4, TRUE, UTC_TIMESTAMP(), 5, 3),

    (19, 'Resident Evil', 'Jogo de ação e sobrevivência com elementos de terror.', 1996,
     240.00, 2, TRUE, UTC_TIMESTAMP(), 5, 2),

    (20, 'Tekken 3', 'Jogo de luta com diversos personagens.', 1997,
     220.00, 3, TRUE, UTC_TIMESTAMP(), 5, 2);


-- 6. Associação entre jogos e gêneros
INSERT INTO tb_jogo_genero (co_jogo, co_genero)
VALUES
    (1, 8),
    (2, 7),
    (3, 2),
    (3, 3),
    (4, 2),
    (4, 8),
    (5, 3),
    (6, 2),
    (6, 4),
    (7, 1),
    (7, 2),
    (8, 1),
    (8, 3),
    (9, 3),
    (10, 2),
    (10, 4),
    (11, 3),
    (12, 5),
    (13, 3),
    (14, 1),
    (15, 1),
    (15, 2),
    (16, 5),
    (17, 2),
    (17, 3),
    (18, 4),
    (19, 1),
    (19, 2),
    (20, 5);