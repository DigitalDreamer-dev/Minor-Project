using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PGHostelLocator
{
    public class PropertyItem : INotifyPropertyChanged
    {
        private string _name;
        private string _locality;
        private string _address;
        private string _propertyType;
        private string _roomType;
        private string _acType;
        private int _roomSizeSqFt;
        private decimal _monthlyRent;
        private int _totalRooms;
        private int _availableRooms;
        private string _facilitiesSummary;
        private string _ownerName;
        private string _ownerPhone;
        private bool _isSaved;
        private List<string> _imagePaths = new List<string>();
        public string MapUrl { get; set; }

        public string EffectiveMapUrl => !string.IsNullOrWhiteSpace(MapUrl)
            ? MapUrl
            : $"https://www.google.com/maps/search/?api=1&query={System.Uri.EscapeDataString($"{Name}, {Address}, {Locality}")}";

        public int PropertyId { get; set; }
        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        public string Locality { get => _locality; set { _locality = value; OnPropertyChanged(); } }
        public string Address { get => _address; set { _address = value; OnPropertyChanged(); } }
        public string PropertyType { get => _propertyType; set { _propertyType = value; OnPropertyChanged(); OnPropertyChanged(nameof(CategoryTag)); } }
        public string RoomType { get => _roomType; set { _roomType = value; OnPropertyChanged(); } }
        public string AcType { get => _acType; set { _acType = value; OnPropertyChanged(); } }

        public int RoomSizeSqFt
        {
            get => _roomSizeSqFt;
            set { _roomSizeSqFt = value; OnPropertyChanged(); OnPropertyChanged(nameof(FormattedRoomSize)); }
        }

        public decimal MonthlyRent { get => _monthlyRent; set { _monthlyRent = value; OnPropertyChanged(); OnPropertyChanged(nameof(FormattedRent)); } }
        public int TotalRooms { get => _totalRooms; set { _totalRooms = value; OnPropertyChanged(); } }

        public int AvailableRooms
        {
            get => _availableRooms;
            set { _availableRooms = value; OnPropertyChanged(); OnPropertyChanged(nameof(AvailabilityText)); OnPropertyChanged(nameof(IsVacant)); }
        }

        public string FacilitiesSummary
        {
            get => _facilitiesSummary;
            set
            {
                _facilitiesSummary = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasWifiText));
                OnPropertyChanged(nameof(HasMealsText));
                OnPropertyChanged(nameof(HasRoWaterText));
                OnPropertyChanged(nameof(HasCctvText));
                OnPropertyChanged(nameof(HasPowerBackupText));
                OnPropertyChanged(nameof(HasLaundryText));
                OnPropertyChanged(nameof(HasParkingText));
            }
        }

        public string OwnerName { get => _ownerName; set { _ownerName = value; OnPropertyChanged(); } }
        public string OwnerPhone { get => _ownerPhone; set { _ownerPhone = value; OnPropertyChanged(); } }

        public bool IsSaved
        {
            get => _isSaved;
            set
            {
                _isSaved = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SaveButtonText));
            }
        }

        public string SaveButtonText => IsSaved ? "♥ Saved" : "♡ Save";

        public List<string> ImagePaths
        {
            get => _imagePaths;
            set
            {
                _imagePaths = value ?? new List<string>();
                OnPropertyChanged();
                OnPropertyChanged(nameof(PrimaryImagePath));
                OnPropertyChanged(nameof(HasPrimaryImage));
                OnPropertyChanged(nameof(PhotoCountBadge));
            }
        }

        public string CategoryTag => PropertyType != null && PropertyType.Contains("Hostel") ? "HOSTEL" : "PG";
        public string FormattedRent => $"₹{MonthlyRent:N0}/mo";
        public string FormattedRoomSize => $"{RoomSizeSqFt} sq. ft.";
        public bool IsVacant => AvailableRooms > 0;
        public string AvailabilityText => AvailableRooms > 0 ? $"{AvailableRooms} of {TotalRooms} Rooms Vacant" : "Full (0 Vacant)";

        public string PrimaryImagePath => ImagePaths != null && ImagePaths.Count > 0 ? ImagePaths.First() : null;
        public bool HasPrimaryImage => !string.IsNullOrEmpty(PrimaryImagePath);
        public string PhotoCountBadge => ImagePaths != null && ImagePaths.Count > 0 ? $"{ImagePaths.Count} Photos" : "No Photos";

        // Side-by-Side Comparison Helpers
        public string HasWifiText => (FacilitiesSummary ?? "").Contains("Wi-Fi") ? "✔ Yes" : "✖ No";
        public string HasMealsText => (FacilitiesSummary ?? "").Contains("Meals") ? "✔ Yes" : "✖ No";
        public string HasRoWaterText => (FacilitiesSummary ?? "").Contains("RO") || (FacilitiesSummary ?? "").Contains("Water") ? "✔ Yes" : "✔ Available";
        public string HasCctvText => (FacilitiesSummary ?? "").Contains("CCTV") ? "✔ Yes" : "✖ No";
        public string HasPowerBackupText => (FacilitiesSummary ?? "").Contains("Power") ? "✔ Yes" : "✖ No";
        public string HasLaundryText => (FacilitiesSummary ?? "").Contains("Laundry") ? "✔ Yes" : "✖ No";
        public string HasParkingText => (FacilitiesSummary ?? "").Contains("Parking") ? "✔ Yes" : "✖ No";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }

    public class BookingRequestItem : INotifyPropertyChanged
    {
        private string _status;

        public int RequestId { get; set; }
        public string StudentName { get; set; }
        public string StudentPhone { get; set; }
        public string CollegeCourse { get; set; }
        public string PropertyName { get; set; }
        public string PreferredRoom { get; set; }
        public string RequestDate { get; set; }
        public string Remarks { get; set; }

        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsPending)); }
        }

        public bool IsPending => Status == "Pending";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}