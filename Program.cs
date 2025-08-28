using Sistema_Estacionamento_com_C_;
using Sistema_Estacionamento_com_C_.Models;


string opcao;
bool exibirMenu = true;

while (exibirMenu)
{
    //Console.Clear();
    Console.WriteLine("Digite a sua opção");
    Console.WriteLine("1 - Qual é o veículo ");
    Console.WriteLine("2 - Placa do veículo");
    Console.WriteLine("3 - Quantidade de horas ");
    Console.WriteLine("4 - Saber valor total ");
    Console.WriteLine("5 - Encerrar");

    opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.WriteLine("Qual é o veiculo: ");
            string veiculo;
            veiculo = Console.ReadLine();
            Console.WriteLine($"Seu modelo de veículo é: {veiculo}");

            break;

        case "2":
            Console.WriteLine("Placa do veículo");
            break;

        case "3":
            Console.WriteLine("Quantidade de horas");
            break;

        case "4":
            Console.WriteLine("Saber valor total");
            break;

        case "5":
            Console.WriteLine("Encerrar");
            exibirMenu = false;
            //Environment.Exit(0);
            break;

        default:
            Console.WriteLine("Opção inválida");
            break;
    }
}

Console.WriteLine("O programa se encerrou"); 