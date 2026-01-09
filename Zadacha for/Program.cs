// See https://aka.ms/new-console-template for more information

//for16
// double A = Convert.ToDouble(Console.ReadLine());
// int N = Convert.ToInt32(Console.ReadLine());
// double I = 1;
// if (N > 0)
// {
//     for (int i = 1; i <= N; i++)
//     {  I *= A; 
//         Console.WriteLine(I);
//     }
// }


// for17
// double A = Convert.ToDouble(Console.ReadLine());
// int N = Convert.ToInt32(Console.ReadLine());
// double sum = 1;
// double I = 1;
// if (N > 0)
// {
//     for (int i = 1; i <= N; i++)
//     {   I *= A;
//         sum += I;
// }
//     Console.WriteLine(sum);
// }



//Array16
// int N = Convert.ToInt32(Console.ReadLine());
// int[] A = new int[N];
// for (int j = 0;j < N;j++)
// {
//     A[j] = Convert.ToInt32(Console.ReadLine());
// }
// for (int j = 0; j < N / 2; j++)
//     {
//         Console.Write(A[j]);
//         Console.Write(A[N - 1 - j]);
//     }
// if (N % 2 != 0)
// {
//     Console.Write(A[N / 2]);
// }







//Array17
int N = Convert.ToInt16(Console.ReadLine());
int[] A = new int[N];
for (int i = 0; i < N; i++)
{
    A[i] = Convert.ToInt16(Console.ReadLine());
}
for (int i = 0; i < N / 2; i += 2)
{
    Console.Write(A[i]);
    Console.Write(A[i + 1]);
    Console.Write(A[N - 1 - i]);
    Console.Write(A[N - 2 - i]);
}
if (N % 2 != 0)
{
    Console.Write(A[N / 2]);
}






