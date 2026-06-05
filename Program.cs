//Programação por Isabella Diniz Pin 1°ano A
Console.Write("Sequência de Fibonacci");
Console.Write("Quantos termos da sequência deseja mostrar? ");
int num = int.Parse(Console.ReadLine());

int a = 0;
int b = 1;

for (int i = 0; i < num; i++)
{
    Console.Write(a + " ");

    int proximo = a + b;
    a = b;
    b = proximo;
}
