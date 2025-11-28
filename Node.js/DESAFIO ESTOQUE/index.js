import fs from 'fs';
import path from 'path';

try {
  const estoquePath = path.resolve('estoque.json');
  const movsPath = path.resolve('movimentacoes.json');

  const arquivoEstoque = fs.readFileSync(estoquePath, 'utf8');
  const dadosEstoque = JSON.parse(arquivoEstoque);

  const arquivoMovs = fs.readFileSync(movsPath, 'utf8');
  const dadosMovs = JSON.parse(arquivoMovs);

  console.log("=== MOVIMENTAÇÕES DE ESTOQUE ===");

  for (let i = 0; i < dadosMovs.movimentacoes.length; i++) {
    const mov = dadosMovs.movimentacoes[i];

    let produtoEncontrado = null;
    for (let j = 0; j < dadosEstoque.estoque.length; j++) {
      if (dadosEstoque.estoque[j].codigoProduto === mov.codigoProduto) {
        produtoEncontrado = dadosEstoque.estoque[j];
        break;
      }
    }

    if (!produtoEncontrado) {
      console.log(`Mov ${mov.id}: Produto ${mov.codigoProduto} não encontrado!`);
      continue;
    }

    const estoqueAntigo = produtoEncontrado.estoque;

    if (mov.tipo.toLowerCase() === 'entrada') {
      produtoEncontrado.estoque += mov.quantidade;
      console.log(`Mov ${mov.id}: ENTRADA de ${mov.quantidade} unidades no produto ${produtoEncontrado.descricaoProduto}`);
    } else if (mov.tipo.toLowerCase() === 'saida') {
      if (mov.quantidade > produtoEncontrado.estoque) {
        console.log(`Mov ${mov.id}: Estoque insuficiente! Tentativa: ${mov.quantidade}, Disponível: ${produtoEncontrado.estoque}`);
        continue;
      }
      produtoEncontrado.estoque -= mov.quantidade;
      console.log(`Mov ${mov.id}: SAÍDA de ${mov.quantidade} unidades do produto ${produtoEncontrado.descricaoProduto}`);
    } else {
      console.log(`Mov ${mov.id}: Tipo inválido - ${mov.tipo}`);
      continue;
    }

    console.log(`   Estoque anterior: ${estoqueAntigo} | Estoque atual: ${produtoEncontrado.estoque}`);
    console.log('---');
  }

} catch (erro) {
  console.log('Erro:', erro.message);
}
