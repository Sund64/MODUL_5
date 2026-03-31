class pemrosesData
{
    public T DapatkanNilaiTerbesar<T>(T t1, T t2, T t3)
    {
        dynamic terbesar = t1;
        dynamic d2 = t2;
        dynamic d3 = t3;

        if (d2 > terbesar)
            {
                terbesar = d2;
            }
            if (d3 > terbesar)
            {
                terbesar = d3;
            }
        return terbesar;
    }
}

class simpleDataBase<T>
{
    List<T> storedData = new List<T>();
    List<DateTime> inputDates = new List<DateTime>();

    public simpleDataBase()
    {
        storedData.Clear();
    }
    public void AddNewData<T>(T data)
    {
        dynamic dataAkhir = data;
        storedData.Add(dataAkhir);
        inputDates.Add(DateTime.Now);
    }

    public void PrintAllData()
    {
        for (int i = 0; i > storedData.Count; i++)
        {
            Console.WriteLine("Data " + (i + 1) + " berisi: " + storedData[i] + ", yang disimpan pada waktu UTC: " + inputDates[i]) ; 
        }
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        pemrosesData pemroses = new pemrosesData();
        simpleDataBase<int> database = new simpleDataBase<int>();

        database.AddNewData<int>(12);
        database.AddNewData<int>(34);
        database.AddNewData<int>(56);

        database.PrintAllData();
                
        double hasil = pemroses.DapatkanNilaiTerbesar<double>(10, 30, 22);
        Console.WriteLine("Nilai terbesar adalah: " + hasil);
    }
}
