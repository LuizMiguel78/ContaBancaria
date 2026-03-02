using fase5;

internal class Program
{
    private static void Main(string[] args)
    {
        ExibirRelatorio(1.5m, new ConversorTrilhoes());


        //TransacaoPix meuPix = new TransacaoPix();

        //meuPix.valor = 15000;
        //meuPix.chavePix = "contanto@gemini.com";

        //TransacaoTed meuTed = new TransacaoTed();
        //meuTed.valor = 6000;

        //Console.WriteLine($"PIX de R$ {meuPix.valor} é válido? {meuPix.Validar()}");
        //Console.WriteLine($"TED de R$ {meuTed.valor} é válido? {meuTed.Validar()} ");
    }

    public static void ExibirRelatorio(decimal valorBruto, ConversorGrandezas conversor)
    {
        decimal valorConvertido = conversor.Converter(valorBruto);
        Console.WriteLine($"Valor convertido: {valorConvertido:N2} {conversor.ObterValor()}");
    }
}