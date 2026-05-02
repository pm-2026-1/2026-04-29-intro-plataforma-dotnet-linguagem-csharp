// Tipada/Compilada
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("TADS");
// Tipagem
int idade = 49; // tipo é pré-definido
double altura = 1.72;
idade = 50; // se variável é do tipo int só pode armazenar inteiros

// tipo inferido (adivinha o tipo pelo valor)
var nome = "Marcio";
string sobrenome = "Torres";
// nome = 10;

var valor = 50.0;

byte a = 255; // 1 byte (8 bits)
short b = 23000; // 2 bytes (16 bits)
int c = 2_100_000_000; // 4 bytes (32 bits)
long d = 1_000_000_000_000; // 8 bytes (64 bits)

Console.WriteLine(byte.MaxValue);
Console.WriteLine(short.MaxValue);

Console.WriteLine(int.MinValue);
Console.WriteLine(int.MaxValue);

Console.WriteLine(long.MaxValue);

// carrinho
// unsigned (sem sinal)
ushort qtd = 65535;
uint valorpositivo = 4_294_967_295;
ulong valorgrandepositivo = 18446744073709551615;
// signed (com sinal)
sbyte b2 = -128;

float v1 = 2.4455F; // 32 bits
double v2 = 2.6623; // 64 bits

// eventuais diferenças de arredondamento
Console.WriteLine(0.1 + 0.1 + 0.1);
// valor monetário
decimal v3 = 0.10M; // monetary
Console.WriteLine(v3 + v3 + v3);

float largura1 = 2.59F; // 32bits
// conversão implícita (implicit casting)
double largura2 = largura1; // 64bits (alargamento)

double lado1 = 5.999; // explícito
float lado2 = (float) lado1; // encolhimento
          // type cast = conversão de tipo
int lado3 = (int) lado1;
Console.WriteLine(lado3); // 5

int i = 80;
Console.WriteLine(i);
char j = (char) i;
Console.WriteLine(j);
Console.WriteLine( (int) 'c' );
Console.WriteLine( (char)('c' - 32) );