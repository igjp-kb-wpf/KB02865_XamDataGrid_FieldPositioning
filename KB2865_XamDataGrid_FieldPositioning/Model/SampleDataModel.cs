using KB2865_XamDataGrid_FieldPositioning.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB2865_XamDataGrid_FieldPositioning.Model
{
    public class SampleDataModel : ObservableObject
    {
		private String _fieldA;

		public String FieldA
		{
			get { return _fieldA; }
			set { _fieldA = value; OnPropertyChanged(); }
		}

		private String _fieldB;

		public String FieldB
		{
			get { return _fieldB; }
			set { _fieldB = value; OnPropertyChanged(); }
		}

		private String _fieldC;

		public String FieldC
		{
			get { return _fieldC; }
			set { _fieldC = value; OnPropertyChanged(); }
		}

		private String _fieldD;

		public String FieldD
		{
			get { return _fieldD; }
			set { _fieldD = value; OnPropertyChanged(); }
		}

		private String _fieldE;

		public String FieldE
		{
			get { return _fieldE; }
			set { _fieldE = value; OnPropertyChanged(); }
		}

		private String _fieldF;

		public String FieldF
		{
			get { return _fieldF; }
			set { _fieldF = value; OnPropertyChanged(); }
		}

		private String _fieldG;

		public String FieldG
		{
			get { return _fieldG; }
			set { _fieldG = value; OnPropertyChanged(); }
		}

		public SampleDataModel()
		{

		}
	}
}
