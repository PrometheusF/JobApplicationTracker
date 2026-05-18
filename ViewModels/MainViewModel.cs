using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using JobApplicationTracker.Commands;
using JobApplicationTracker.Models;
using JobApplicationTracker.Services;

namespace JobApplicationTracker.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _databaseService;
        private ObservableCollection<JobApplication> _allApplications;

        private string _company = string.Empty;
        private string _position = string.Empty;
        private string _location = string.Empty;
        private string _status = "Applied";
        private string _notes = string.Empty;
        private DateTime _applicationDate = DateTime.Today;
        private string _searchText = string.Empty;
        private string _selectedFilter = "All";
        private JobApplication? _selectedApplication;

        public ObservableCollection<JobApplication> Applications { get; set; }

        public int TotalCount => _allApplications.Count;
        public int AppliedCount => _allApplications.Count(item => item.Status == "Applied");
        public int InterviewCount => _allApplications.Count(item => item.Status == "Interview");
        public int RejectedCount => _allApplications.Count(item => item.Status == "Rejected");
        public int OfferCount => _allApplications.Count(item => item.Status == "Offer");

        public string[] StatusOptions { get; } =
        {
            "Applied",
            "Interview",
            "Rejected",
            "Offer"
        };

        public string[] FilterOptions { get; } =
        {
            "All",
            "Applied",
            "Interview",
            "Rejected",
            "Offer"
        };

        public string Company
        {
            get => _company;
            set
            {
                _company = value;
                OnPropertyChanged(nameof(Company));
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                _position = value;
                OnPropertyChanged(nameof(Position));
            }
        }

        public string Location
        {
            get => _location;
            set
            {
                _location = value;
                OnPropertyChanged(nameof(Location));
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public string Notes
        {
            get => _notes;
            set
            {
                _notes = value;
                OnPropertyChanged(nameof(Notes));
            }
        }

        public DateTime ApplicationDate
        {
            get => _applicationDate;
            set
            {
                _applicationDate = value;
                OnPropertyChanged(nameof(ApplicationDate));
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                ApplyFilters();
            }
        }

        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                _selectedFilter = value;
                OnPropertyChanged(nameof(SelectedFilter));
                ApplyFilters();
            }
        }

        public JobApplication? SelectedApplication
        {
            get => _selectedApplication;
            set
            {
                _selectedApplication = value;
                OnPropertyChanged(nameof(SelectedApplication));

                if (_selectedApplication != null)
                {
                    Company = _selectedApplication.Company;
                    Position = _selectedApplication.Position;
                    Location = _selectedApplication.Location;
                    Status = _selectedApplication.Status;
                    Notes = _selectedApplication.Notes;
                    ApplicationDate = _selectedApplication.ApplicationDate;
                }
            }
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public MainViewModel()
        {
            _databaseService = new DatabaseService();

            _allApplications = new ObservableCollection<JobApplication>(
                _databaseService.GetApplications()
            );

            Applications = new ObservableCollection<JobApplication>(_allApplications);

            AddCommand = new RelayCommand(_ => AddApplication());
            UpdateCommand = new RelayCommand(_ => UpdateApplication(), _ => SelectedApplication != null);
            DeleteCommand = new RelayCommand(_ => DeleteApplication(), _ => SelectedApplication != null);
            ClearCommand = new RelayCommand(_ => ClearForm());

            UpdateDashboardCounts();
        }

        private void AddApplication()
        {
            if (string.IsNullOrWhiteSpace(Company) || string.IsNullOrWhiteSpace(Position))
                return;

            var application = new JobApplication
            {
                Company = Company.Trim(),
                Position = Position.Trim(),
                Location = Location.Trim(),
                Status = Status,
                Notes = Notes.Trim(),
                ApplicationDate = ApplicationDate
            };

            _databaseService.AddApplication(application);
            ReloadApplications();
            ClearForm();
        }

        private void UpdateApplication()
        {
            if (SelectedApplication == null)
                return;

            SelectedApplication.Company = Company.Trim();
            SelectedApplication.Position = Position.Trim();
            SelectedApplication.Location = Location.Trim();
            SelectedApplication.Status = Status;
            SelectedApplication.Notes = Notes.Trim();
            SelectedApplication.ApplicationDate = ApplicationDate;

            _databaseService.UpdateApplication(SelectedApplication);
            ReloadApplications();
            ClearForm();
        }

        private void DeleteApplication()
        {
            if (SelectedApplication == null)
                return;

            _databaseService.DeleteApplication(SelectedApplication.Id);
            ReloadApplications();
            ClearForm();
        }

        private void ReloadApplications()
        {
            _allApplications = new ObservableCollection<JobApplication>(
                _databaseService.GetApplications()
            );

            ApplyFilters();
            UpdateDashboardCounts();
        }

        private void ApplyFilters()
        {
            var filtered = _allApplications.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(item =>
                    item.Company.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    item.Position.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    item.Location.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                );
            }

            if (SelectedFilter != "All")
            {
                filtered = filtered.Where(item => item.Status == SelectedFilter);
            }

            Applications.Clear();

            foreach (var item in filtered)
            {
                Applications.Add(item);
            }
        }

        private void UpdateDashboardCounts()
        {
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(AppliedCount));
            OnPropertyChanged(nameof(InterviewCount));
            OnPropertyChanged(nameof(RejectedCount));
            OnPropertyChanged(nameof(OfferCount));
        }

        private void ClearForm()
        {
            Company = string.Empty;
            Position = string.Empty;
            Location = string.Empty;
            Status = "Applied";
            Notes = string.Empty;
            ApplicationDate = DateTime.Today;
            SelectedApplication = null;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}