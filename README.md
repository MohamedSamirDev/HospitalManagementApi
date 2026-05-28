# 🏥 Hospital Management System — REST API

A comprehensive Hospital Management REST API built with **ASP.NET Core 8** and **SQL Server**, featuring JWT Authentication, Role-Based Authorization, and full CRUD operations across all hospital departments.

---

## 🛠️ Tech Stack

| Technology | Version |
|---|---|
| ASP.NET Core | 8.0 |
| Entity Framework Core | 8.0 |
| SQL Server | LocalDB / MSSQL |
| ASP.NET Core Identity | 8.0 |
| JWT Bearer Authentication | 8.0 |
| AutoMapper | 12.0 |
| Swagger / Swashbuckle | 6.6 |

---

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server or LocalDB
- Visual Studio 2022 / VS Code

### Setup

```bash
# 1. Clone the repo
git clone https://github.com/your-username/HospitalManagement.git

# 2. Update connection string in appsettings.json
"DefaultConnection": "Your_Connection_String_Here"

# 3. Apply migrations
dotnet ef database update

# 4. Run the project
dotnet run
```

> The app automatically seeds roles and default users on first run.

### Swagger UI
https://localhost:{port}/swagger

---

## 👥 Roles & Default Users

| Role | Email | Password |
|---|---|---|
| Admin | ABoSamir@hospital.com | Admin@123 |
| Secretary | nahla@hospital.com | Secretary@123 |
| Doctor | ahmed@hospital.com | Doctor@123 |
| Pharmacist | Baha@hospital.com | Baha@123 |
| Nurse | nour@hospital.com | Nurse@123 |
| Patient | mohamed@hospital.com | Patient@123 |

---

## 🔐 Authentication

All endpoints (except `/api/auth/login` and `/api/auth/register`) require a **Bearer Token**.
POST /api/auth/login
POST /api/auth/register

Add the token to Swagger via the **Authorize** button, or in headers:
Authorization: Bearer {your_token}

---

## 📋 API Endpoints

### 🔑 Auth
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| POST | `/api/auth/register` | Register new user | Public |
| POST | `/api/auth/login` | Login & get JWT token | Public |

### 👨‍⚕️ Doctors
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/doctor` | Get all doctors | All authenticated |
| GET | `/api/doctor/{id}` | Get doctor by ID | All authenticated |
| GET | `/api/doctor/specialty/{id}` | Get doctors by specialty | All authenticated |
| POST | `/api/doctor` | Add new doctor | Admin |
| PUT | `/api/doctor/{id}` | Update doctor | Admin |
| DELETE | `/api/doctor/{id}` | Delete doctor | Admin |

### 🏷️ Specialties
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/specialties` | Get all specialties | All authenticated |
| GET | `/api/specialties/{id}` | Get specialty with doctors | All authenticated |
| POST | `/api/specialties` | Add specialty | Admin |
| PUT | `/api/specialties/{id}` | Update specialty | Admin |
| DELETE | `/api/specialties/{id}` | Delete specialty | Admin |

### 🧑‍🤝‍🧑 Patients
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/patient` | Get all patients | Admin, Secretary, Doctor |
| GET | `/api/patient/{id}` | Get patient by ID | Admin, Secretary, Doctor |
| GET | `/api/patient/national-id/{id}` | Get by National ID | Admin, Secretary, Doctor |
| POST | `/api/patient` | Register new patient | Admin, Secretary |
| PUT | `/api/patient/{id}` | Update patient | Admin, Secretary |
| DELETE | `/api/patient/{id}` | Delete patient | Admin |

### 📅 Appointments
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/appointments` | Get all appointments | Admin, Secretary |
| GET | `/api/appointments/{id}` | Get by ID | Admin, Secretary |
| GET | `/api/appointments/patient-id/{id}` | Get by patient | Admin, Secretary, Doctor |
| GET | `/api/appointments/doctor-id/{id}` | Get by doctor | Admin, Secretary, Doctor |
| GET | `/api/appointments/by-date?date=` | Get by date | Admin, Secretary |
| POST | `/api/appointments` | Book appointment | Admin, Secretary |
| PUT | `/api/appointments/{id}/status` | Update status | Admin, Secretary, Doctor |
| DELETE | `/api/appointments/{id}` | Delete appointment | Admin |

### 🛏️ Rooms & Beds
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/room` | Get all rooms | Admin, Secretary |
| GET | `/api/room/available` | Get available rooms | Admin, Secretary |
| GET | `/api/room/type/{type}` | Get by type (ICU, General...) | Admin, Secretary |
| POST | `/api/room` | Add room | Admin |
| PUT | `/api/room/{id}` | Update room | Admin |
| DELETE | `/api/room/{id}` | Delete room | Admin |
| GET | `/api/bed` | Get all beds | Admin, Secretary |
| GET | `/api/bed/available` | Get available beds | Admin, Secretary |
| GET | `/api/bed/room/{roomId}` | Get beds in a room | Admin, Secretary |
| POST | `/api/bed` | Add bed | Admin |
| PATCH | `/api/bed/{id}/status` | Set bed to Maintenance | Admin |
| DELETE | `/api/bed/{id}` | Delete bed | Admin |

### 🏨 Admissions
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/admissions` | Get all admissions | Admin, Secretary, Nurse |
| GET | `/api/admissions/active` | Get currently admitted | Admin, Secretary, Nurse, Doctor |
| GET | `/api/admissions/{id}` | Get by ID | All authenticated |
| GET | `/api/admissions/patient/{id}` | Get patient history | Admin, Secretary, Doctor, Nurse |
| POST | `/api/admissions` | Admit patient | Admin, Secretary |
| PATCH | `/api/admissions/{id}/discharge` | Discharge patient | Admin, Secretary |

### 🗂️ Medical Records
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/medicalrecords` | Get all records | Admin, Secretary |
| GET | `/api/medicalrecords/{id}` | Get by ID | All authenticated |
| GET | `/api/medicalrecords/patient/{id}` | Get patient records | Admin, Secretary, Doctor |
| GET | `/api/medicalrecords/doctor/{id}` | Get doctor records | Admin, Doctor |
| POST | `/api/medicalrecords` | Create record | Doctor |
| PUT | `/api/medicalrecords/{id}` | Update record | Doctor |
| DELETE | `/api/medicalrecords/{id}` | Delete record | Admin |

### 💊 Prescriptions
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/prescriptions` | Get all | Admin, Pharmacist |
| GET | `/api/prescriptions/{id}` | Get by ID | All authenticated |
| GET | `/api/prescriptions/patient/{id}` | Get by patient | Admin, Doctor, Pharmacist |
| GET | `/api/prescriptions/medicalrecord/{id}` | Get by record | Admin, Doctor, Pharmacist |
| POST | `/api/prescriptions` | Create prescription | Doctor |
| DELETE | `/api/prescriptions/{id}` | Delete | Admin, Doctor |

### 🧪 Pharmacy
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/pharmacy` | Get all dispenses | Admin, Pharmacist |
| GET | `/api/pharmacy/{id}` | Get by ID | Admin, Pharmacist |
| POST | `/api/pharmacy/dispense` | Dispense prescription | Pharmacist |
| POST | `/api/pharmacy/reject/{prescriptionId}` | Reject prescription | Pharmacist |

### 💉 Medicines
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/medicines` | Get all | All authenticated |
| GET | `/api/medicines/{id}` | Get by ID | All authenticated |
| GET | `/api/medicines/category/{id}` | Get by category | All authenticated |
| GET | `/api/medicines/lowstock` | Low stock alert | Admin, Pharmacist |
| GET | `/api/medicines/nearexpiry` | Near expiry alert | Admin, Pharmacist |
| POST | `/api/medicines` | Add medicine | Admin |
| PUT | `/api/medicines/{id}` | Update medicine | Admin |
| PATCH | `/api/medicines/{id}/addstock` | Add stock | Admin, Pharmacist |
| DELETE | `/api/medicines/{id}` | Delete | Admin |

### 🧾 Invoices
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/invoices` | Get all | Admin, Secretary |
| GET | `/api/invoices/{id}` | Get by ID | All authenticated |
| GET | `/api/invoices/patient/{id}` | Get patient invoices | Admin, Secretary |
| GET | `/api/invoices/status/{status}` | Get by status | Admin, Secretary |
| POST | `/api/invoices` | Create invoice | Admin, Secretary |
| PATCH | `/api/invoices/{id}/status` | Update status | Admin, Secretary |
| DELETE | `/api/invoices/{id}` | Delete | Admin |

### 🕐 Shifts & Schedules
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/shifts` | Get all shifts | All |
| POST | `/api/shifts` | Create shift | Admin |
| PUT | `/api/shifts/{id}` | Update shift | Admin |
| DELETE | `/api/shifts/{id}` | Delete shift | Admin |
| GET | `/api/doctorschedules` | Get all doctor schedules | Admin, Secretary |
| GET | `/api/doctorschedules/doctor/{id}` | Get doctor's schedule | Admin, Secretary, Doctor |
| GET | `/api/doctorschedules/day/{day}` | Get by day | Admin, Secretary |
| POST | `/api/doctorschedules` | Assign doctor to shift | Admin |
| PUT | `/api/doctorschedules/{id}` | Update schedule | Admin |
| DELETE | `/api/doctorschedules/{id}` | Delete | Admin |
| GET | `/api/nurseschedules` | Get all nurse schedules | Admin, Secretary |
| GET | `/api/nurseschedules/nurse/{id}` | Get nurse's schedule | Admin, Secretary, Nurse |
| GET | `/api/nurseschedules/date/{date}` | Get by date | Admin, Secretary |
| POST | `/api/nurseschedules` | Assign nurse to shift | Admin |
| PUT | `/api/nurseschedules/{id}` | Update | Admin |
| DELETE | `/api/nurseschedules/{id}` | Delete | Admin |

### 🏢 Secretary
| Method | Endpoint | Description | Roles |
|---|---|---|---|
| GET | `/api/secretary` | Get all secretaries | Admin |
| GET | `/api/secretary/{id}` | Get by ID | Admin |
| POST | `/api/secretary` | Create (+ creates user account) | Admin |
| PUT | `/api/secretary/{id}` | Update | Admin |
| DELETE | `/api/secretary/{id}` | Delete (+ deletes user) | Admin |

---

## 🗃️ Database Schema
Users (Identity)
├── Doctors → Specialties
├── Patients → Appointments → Doctors
├── Secretaries → Users, Doctors
├── Rooms → Beds
├── PatientAdmissions → Patients, Beds, Doctors
├── MedicalRecords → Patients, Doctors, Appointments
│   └── Prescriptions → PrescriptionItems → Medicines
├── PharmacyDispenses → Prescriptions
├── Invoices → InvoiceItems
├── Shifts
│   ├── DoctorSchedules → Doctors
│   └── NurseSchedules → Rooms
└── MedicineCategories → Medicines

---

## ✅ Key Features

- 🔐 JWT Authentication with Role-Based Authorization (6 roles)
- 🏥 Full patient lifecycle: Registration → Appointment → Admission → Discharge
- 💊 Pharmacy workflow: Prescription → Stock Check → Dispense → Stock Deduction
- 🧾 Invoice management with line items
- 📅 Doctor & Nurse scheduling with conflict detection
- 🛏️ Automatic bed status management on admission/discharge
- 📋 Medical records with prescriptions history
- 🌱 Auto seed of roles and users on startup

---

## 👨‍💻 Author

**Mohamed Samir**
