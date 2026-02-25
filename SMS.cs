using System;

class Student
{
    public int roll;
    public string name;
    public int marks;

    public Student(int r,string n,int m)
    {
        roll=r;
        name=n;
        marks=m;
    }

    public void show()
    {
        Console.WriteLine(roll+" "+name+" "+marks);
    }
}



class Program
{
    static void Main()
    {
        Student[] s=new Student[10];
        int count=0;

        int ch=0;

        while(ch!=6)
        {
            Console.WriteLine("1 add");
            Console.WriteLine("2 show");
            Console.WriteLine("3 update");
            Console.WriteLine("4 delete");
            Console.WriteLine("6 exit");

            ch=Convert.ToInt32(Console.ReadLine());


            if(ch==1)
            {
                Console.WriteLine("roll");
                int r=Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("name");
                string n=Console.ReadLine();

                Console.WriteLine("marks");
                int m=Convert.ToInt32(Console.ReadLine());

                s[count]=new Student(r,n,m);
                count++;
            }


            else if(ch==2)
            {
                for(int i=0;i<count;i++)
                s[i].show();
            }


            else if(ch==3)
            {
                Console.WriteLine("enter roll to update");

                int r=Convert.ToInt32(Console.ReadLine());

                for(int i=0;i<count;i++)
                {
                    if(s[i].roll==r)
                    {
                        Console.WriteLine("new name");
                        s[i].name=Console.ReadLine();

                        Console.WriteLine("new marks");
                        s[i].marks=Convert.ToInt32(Console.ReadLine());
                    }
                }
            }


            else if(ch==4)
            {
                Console.WriteLine("enter roll to delete");

                int r=Convert.ToInt32(Console.ReadLine());

                for(int i=0;i<count;i++)
                {
                    if(s[i].roll==r)
                    {
                        for(int j=i;j<count-1;j++)
                        s[j]=s[j+1];

                        count--;
                    }
                }
            }

        }

    }
}