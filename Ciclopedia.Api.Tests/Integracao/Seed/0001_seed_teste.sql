-- sets primeiro: ciclos.set e cartas.set são FK para sets.setCode
INSERT INTO sets (setCode, setName, setSymbol) VALUES ('tst', 'Conjunto Teste', NULL);
INSERT INTO sets (setCode, setName, setSymbol) VALUES ('out', 'Outro Conjunto', NULL);

-- 3 ciclos; cada filtro tem pelo menos um que passa e um que não passa
INSERT INTO ciclos (slug, nome_en, nome_pt, set, year, artCoherent, rarity, structure, colors) VALUES ('raro',         'Rare Cycle',     'Ciclo Raro Mágico',  'tst', 2020, false, 'rare',     '5-mono',    'WUBRG');
INSERT INTO ciclos (slug, nome_en, nome_pt, set, year, artCoherent, rarity, structure, colors) VALUES ('incomum',      'Uncommon Cycle', 'Ciclo Incomum',      'out', 2021, false, 'uncommon', '5-aliadas', 'W');
INSERT INTO ciclos (slug, nome_en, nome_pt, set, year, artCoherent, rarity, structure, colors) VALUES ('sem-raridade', 'Unrated Cycle',  'Ciclo Sem Raridade', NULL,  NULL, false, NULL,       NULL,        '');

-- cartas só no 'raro', inseridas fora de ordem para provar o ORDER BY posicao
INSERT INTO cartas (id, ciclo, posicao, nome_en, nome_pt, set, rarity, cmc, typeLine, typelinept, image, artCrop, scryfallId, releasedAt, collectorNumber) VALUES (3, 'raro', 2, 'Test Relic',  'Relíquia de Teste', 'tst', 'rare', 3, 'Artifact', 'Artefato', 'https://example.test/c3.jpg', 'https://example.test/c3-art.jpg', 'c3000000-0000-0000-0000-000000000000', '2020-01-10', '3');
INSERT INTO cartas (id, ciclo, posicao, nome_en, nome_pt, set, rarity, cmc, typeLine, typelinept, image, artCrop, scryfallId, releasedAt, collectorNumber) VALUES (2, 'raro', 1, 'Test Hybrid', 'Híbrido de Teste',  'tst', 'rare', 2, 'Creature', 'Criatura', 'https://example.test/b2.jpg', 'https://example.test/b2-art.jpg', 'b2000000-0000-0000-0000-000000000000', '2020-01-10', '2');
INSERT INTO cartas (id, ciclo, posicao, nome_en, nome_pt, set, rarity, cmc, typeLine, typelinept, image, artCrop, scryfallId, releasedAt, collectorNumber) VALUES (1, 'raro', 0, 'Test Angel',  'Anjo de Teste',     'tst', 'rare', 1, 'Creature', 'Criatura', 'https://example.test/a1.jpg', 'https://example.test/a1-art.jpg', 'a1000000-0000-0000-0000-000000000000', '2020-01-10', '1');

-- cores: carta 1 = W; carta 2 = G e U, inseridas fora da ordem WUBRG; carta 3 = incolor (sem linha)
INSERT INTO carta_cor (carta_id, cor) VALUES (1, 'W');
INSERT INTO carta_cor (carta_id, cor) VALUES (2, 'G');
INSERT INTO carta_cor (carta_id, cor) VALUES (2, 'U');
