namespace Vehicle
{
    public class Vehicle
    {
        private string _model;
        private string _make;
        private string _vin;
        private int _year;
        private DateTime _manufacturing_date;
        private DateTime? _first_registration_date;
        private DateTime _last_service_date;
        private int _mileage;
        private string _color;
        private decimal _price;
        private bool _isOperational = true;

        // Constructors
        public Vehicle(string color, string make, string model, int year, string vin, decimal price)
        {
            Make = make;
            Model = model;
            Color = color;
            Price = price;
            Year = year;
            VIN = vin;
            ManufacturingDate = new DateTime(year, 6, 15); // Default mid-year
        }

        // Properties with validation
        public string Make
        {
            get => _make;
            set => _make = !string.IsNullOrWhiteSpace(value) ? value :
                throw new ArgumentException("Make cannot be empty");
        }

        public string Model
        {
            get => _model;
            set => _model = !string.IsNullOrWhiteSpace(value) ? value :
                throw new ArgumentException("Model cannot be empty");
        }

        public string VIN
        {
            get => _vin;
            set => _vin = !string.IsNullOrWhiteSpace(value) && value.Length >= 17 ?
                value.ToUpper() : throw new ArgumentException("VIN must be at least 17 characters");
        }

        public int Year
        {
            get => _year;
            set => _year = (value >= 1886 && value <= DateTime.Now.Year + 1) ?
                value : throw new ArgumentException($"Year must be between 1886 and {DateTime.Now.Year + 1}");
        }

        public DateTime ManufacturingDate
        {
            get => _manufacturing_date;
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Manufacturing date cannot be in the future");
                if (value.Year < 1886)
                    throw new ArgumentException("Manufacturing year cannot be before 1886");
                _manufacturing_date = value;
            }
        }

        public DateTime? FirstRegistrationDate
        {
            get => _first_registration_date;
            set
            {
                if (value.HasValue)
                {
                    if (value < _manufacturing_date)
                        throw new ArgumentException("Registration date cannot be before manufacturing");
                    if (value > DateTime.Now.AddDays(30))
                        throw new ArgumentException("Registration date cannot be more than 30 days in future");
                    _first_registration_date = value;
                }
            }
        }

        public DateTime LastServiceDate
        {
            get => _last_service_date;
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Service date cannot be in the future");
                _last_service_date = value;
            }
        }

        public int Mileage
        {
            get => _mileage;
            set => _mileage = value >= 0 ? value :
                throw new ArgumentException("Mileage cannot be negative");
        }

        public string Color
        {
            get => _color;
            set => _color = !string.IsNullOrWhiteSpace(value) ? value : "Unknown";
        }

        public decimal Price
        {
            get => _price;
            set => _price = value >= 0 ? value :
                throw new ArgumentException("Price cannot be negative");
        }

        public bool IsOperational
        {
            get => _isOperational;
            set => _isOperational = value;
        }

        // Calculated properties
        public int AgeInYears => DateTime.Now.Year - _manufacturing_date.Year;
        public bool IsUnderWarranty => _manufacturing_date.AddYears(3) > DateTime.Now;
        public bool IsServiceDue => (DateTime.Now - _last_service_date).TotalDays > 365 ||
                                   (_mileage % 15000) >= 14000;
        public bool IsRegistered => _first_registration_date.HasValue;
        public bool IsNew => !_first_registration_date.HasValue && _mileage < 100;

        // Methods
        public virtual void DisplayInfo()
        {
            Console.WriteLine(new string('=', 40));
            Console.WriteLine($"VEHICLE: {_year} {_make} {_model}");
            Console.WriteLine($"VIN: {_vin}");
            Console.WriteLine($"Color: {_color}");
            Console.WriteLine($"Mileage: {_mileage:N0} km");
            Console.WriteLine($"Manufactured: {_manufacturing_date:yyyy-MM-dd}");
            if (_first_registration_date.HasValue)
                Console.WriteLine($"Registered: {_first_registration_date.Value:yyyy-MM-dd}");
            Console.WriteLine($"Price: ${_price:N2}");
            Console.WriteLine($"Status: {(_isOperational ? "✅ Operational" : "❌ Out of Service")}");
            Console.WriteLine($"Warranty: {(IsUnderWarranty ? "✅ Active" : "❌ Expired")}");
            Console.WriteLine($"Service: {(IsServiceDue ? "⚠️ Due" : "✅ Current")}");
        }

        public void Service(int newMileage)
        {
            if (newMileage < _mileage)
                throw new ArgumentException("New mileage cannot be less than current");

            _mileage = newMileage;
            _last_service_date = DateTime.Now;
        }

        public decimal CalculateCurrentValue()
        {
            // Simple depreciation: 20% first year, 15% subsequent years
            double depreciationRate = AgeInYears == 0 ? 0.20 : 0.15;
            decimal currentValue = _price;

            for (int i = 0; i < AgeInYears; i++)
            {
                currentValue *= (decimal)(1 - depreciationRate);
            }

            return Math.Max(currentValue, _price * 0.10m); // Minimum 10% of original
        }

        public virtual string GetVehicleType() => "Generic Vehicle";

        public override string ToString() => $"{_year} {_make} {_model} ({_vin})";

        public override bool Equals(object obj) =>
            obj is Vehicle other && _vin == other._vin;

        public override int GetHashCode() => _vin?.GetHashCode() ?? 0;
    }
}