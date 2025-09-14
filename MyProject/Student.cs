using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MyProject
{
	internal class Student
	{
		
		//private string name;//שם התלמיד
		private int age;//גיל התלמיד
		private int kita;//כיתה של התלמיד
		
		public string Name
		{
			get;
			set;
		}

	public int Age
		{
			get
			{
				return age;
			}
			set {
				if (value > 0 && value <= 18) age = value;
			}
		}

		/// <summary>
		/// פעולה בונה ליצירת תלמיד
		/// </summary>
		/// <param name="name"></param>
		/// <param name="age"></param>
		/// <param name="kita"></param>
		public Student(string name, int age, int kita)
		{
			this.name = name;
			this.age = age;
			this.kita = kita;
		}

		//public string GetName()
		//{
		//	return name;
		//}
		//public int GetAge()
		//{
		//	return age;
		//}
		//public int GetKita()
		//{
		//	return kita;
		//}
		//public void SetName(string name)
		//{
		//	this.name = name;
		//}
		//public void SetAge(int age)
		//{
		//	if(age>0 && age<120)
		//		this.age = age;
		//}
		//public void SetKita(int kita)
		//{
		//	this.kita = kita;
		//}
	}
}
