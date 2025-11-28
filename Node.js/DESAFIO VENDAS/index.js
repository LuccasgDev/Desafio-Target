import fs from "fs";

function calcularComissao(valor) {
  if (valor < 100) {
    return 0;
  } else if (valor < 500) {
    return valor * 0.01;
  } else {
    return valor * 0.05;
  }
}

try {
  const arquivo = fs.readFileSync("vendas.json", "utf8");
  const dados = JSON.parse(arquivo);

  const comissoes = {};
  for (let i = 0; i < dados.vendas.length; i++) {
    const venda = dados.vendas[i];
    const vendedor = venda.vendedor || venda.vendendor;
    const valor = Number(venda.valor);

    const comissao = calcularComissao(valor);

    if (comissoes[vendedor] === undefined) {
      comissoes[vendedor] = 0;
    }

    comissoes[vendedor] += comissao;
  }

  console.log("=== COMISSÕES POR VENDEDOR ===");
  for (const vendedor in comissoes) {
    console.log(`${vendedor}: R$ ${comissoes[vendedor].toFixed(2)}`);
  }
} catch (erro) {
  console.log("Erro ao ler o arquivo:", erro.message);
}
