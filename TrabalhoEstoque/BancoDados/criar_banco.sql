-- Script para criar o banco - PostgreSQL
CREATE DATABASE estoque;

\c estoque;

CREATE TABLE produto (
    id_produto SERIAL PRIMARY KEY,
    nome VARCHAR(50) NOT NULL,
    preco DECIMAL(10,2) NOT NULL,
    quantidade INTEGER DEFAULT 0
);

-- Dados de exemplo
INSERT INTO produto (nome, preco, quantidade) VALUES 
('Notebook Dell', 2500.00, 10),
('Mouse Microsoft', 45.90, 25);
