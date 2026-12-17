using KB2865_XamDataGrid_FieldPositioning.Infrastructure;
using KB2865_XamDataGrid_FieldPositioning.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB2865_XamDataGrid_FieldPositioning
{
    public class MainWindowViewModel : ObservableObject
    {
		private ObservableCollection<SampleDataModel> _sampleData;

		public ObservableCollection<SampleDataModel> SampleData
		{
			get { return _sampleData; }
			set { _sampleData = value; OnPropertyChanged(); }
		}

		public MainWindowViewModel()
		{
			_sampleData = new ObservableCollection<SampleDataModel>();
			_sampleData.Add(new SampleDataModel() { FieldA = "FieldA", FieldB = "FieldB", FieldC = "FieldC", FieldD = "FieldD", FieldE = "FieldE", FieldF = "FieldF", FieldG = "FieldG" });
		}
	}
}
