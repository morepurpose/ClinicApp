# Clinic Management System

A Windows Forms (.NET 8, C# 12) application for managing clinic operations, including patients, doctors, laboratory tests, and receptionists.

## Features

- **User Roles:** Admin, Doctor, Receptionist
- **Login System:** Role-based authentication
- **Patient Management:** Add, edit, delete, and view patients
- **Doctor Management:** Add, edit, delete, and view doctors
- **Lab Test Management:** Manage laboratory tests and results
- **Dashboard:** View statistics for patients, doctors, tests, and HIV-positive cases

## Screenshots

> _Add screenshots of your app here (optional)_

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio 2022 or later](https://visualstudio.microsoft.com/)
- SQL Server LocalDB (used for the included `.mdf` database file)

### Setup

1. **Clone the repository:**
    ```sh
    git clone https://github.com/your-username/your-repo-name.git
    cd your-repo-name
    ```

2. **Open the solution in Visual Studio.**

3. **Restore NuGet packages** if prompted.

4. **Check the database connection string:**
    - The app uses a LocalDB `.mdf` file. Make sure the path in the connection string matches your environment.
    - Example in `Login.cs` and other files:
      ```
      @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ngoph\OneDrive\Documents\ClinicDb.mdf;Integrated Security=True;Connect Timeout=30"
      ```
    - Update the path if needed.

5. **Build and run the application.**

### Default Admin Login

- **Username:** `Admin`
- **Password:** `Password`

## Project Structure

- `Clinic/Clinic/Clinic/` - Main application source code
- `ClinicDb.mdf` - LocalDB database file

## Contributing

Contributions are welcome! Please open issues or submit pull requests.

## License

This project is licensed under the [MIT License](LICENSE).

## Disclaimer

This project is for educational/demo purposes. Do not use in production without proper security review.
