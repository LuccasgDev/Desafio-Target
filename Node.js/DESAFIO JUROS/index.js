import fs from "fs";
import path from "path";

try {
    const caminhoArquivo = path.join("juros.json");
    const arquivo = fs.readFileSync(caminhoArquivo, "utf-8");
    const dados = JSON.parse(arquivo);

    const valor = dados.valor;
    const dataVencimentoStr = dados.dataVencimento;

    const partesData = dataVencimentoStr.split("-");
    const ano = parseInt(partesData[0]);
    const mes = parseInt(partesData[1]) - 1; 
    const dia = parseInt(partesData[2]);
    
    const dataVencimento = new Date(ano, mes, dia);
    
    const hoje = new Date();
    hoje.setHours(0, 0, 0, 0);

    const diferencaMs = hoje - dataVencimento;

    const diasAtrasado = Math.floor(diferencaMs / (1000 * 60 * 60 * 24));

    console.log('=== CÁLCULO DE JUROS ===');
    console.log(`Valor original: R$ ${valor.toFixed(2)}`);
    console.log(`Data de vencimento: ${dataVencimentoStr}`);
    console.log(`Data de hoje: ${hoje.toISOString().split('T')[0]}`);
    console.log(`Dias de atraso: ${diasAtrasado}`);

    if (diasAtrasado <= 0) {
        console.log("Sem dias atrasados - sem juros a pagar");
    } else {
        const taxaDias = 0.025;
        const juros = valor * taxaDias * diasAtrasado;
        const totalPagar = valor + juros;

        console.log(`Juros (2.5% ao dia): R$ ${juros.toFixed(2)}`);
        console.log(`Total a pagar: R$ ${totalPagar.toFixed(2)}`);
    }

} catch (erro) {
    console.log('Erro:', erro.message);
}
