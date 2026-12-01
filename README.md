# Mailora – Email Management Application

Mailora is a web-based email management application developed with ASP.NET Core MVC. It provides user authentication, email verification, password recovery, profile management, and email organization features through a modern and responsive interface.

The application includes essential email management functionalities such as inbox, sent messages, drafts, starred messages, trash, notifications, categories, and account settings.

---

## Screenshots

### Authentication

#### Register

Users can create a new account by providing the required registration information.

#### Sign In

Users can securely log in to their accounts using their username and password.

![Sign In](MYAcademy_IdentityEmailProject/wwwroot/Images/signin.png)

![Register](MYAcademy_IdentityEmailProject/wwwroot/Images/Register.png)

#### Email Verification

Newly registered users can verify their email addresses using a verification code sent via SMTP.

![Email Verification](MYAcademy_IdentityEmailProject/wwwroot/Images/verifymail.png)

#### Email Verification Code

![Verification Code](MYAcademy_IdentityEmailProject/wwwroot/Images/sifre1.png)

#### Password Recovery

Users can initiate the password recovery process when they forget their passwords.

![Forgot Password](MYAcademy_IdentityEmailProject/wwwroot/Images/sifre2.png)

#### Verification Code Confirmation

![Verification Code Confirmation](MYAcademy_IdentityEmailProject/wwwroot/Images/sifre3.png)

#### Verification Code Entry

![Verification Code Entry](MYAcademy_IdentityEmailProject/wwwroot/Images/sifre4.png)

#### Reset Password

Users can set a new password after completing the verification process.

![Reset Password](MYAcademy_IdentityEmailProject/wwwroot/Images/sifre5.png)

---

## Email Management

### 📊 Dashboard

The Mailora Dashboard provides a dynamic overview of the user's email activity. All statistics are retrieved directly from the database and presented through summary cards and visual charts.

#### Dashboard Features

- **Statistics Cards:** Overview of inbox, sent messages, drafts, starred messages, and trash.
- **Message Categories:** Visual representation of message distribution by category.
- **Message Activity:** Tracking message activity over the last 28 days through charts.
- **Recent Messages:** Quick access to the user's latest messages.
- **Unread Messages:** Monitoring unread message status.

### Dashboard Screenshot

![Mailora Dashboard](MYAcademy_IdentityEmailProject/wwwroot/Images/dashboard.png)


### ✉️ Compose New Message

The Compose New Message page allows users to create and send emails through a user-friendly interface with rich-text editing capabilities.

- **Recipient:** Enter the recipient's email address.
- **Category Selection:** Assign a category to the message.
- **Subject:** Specify the subject of the email.
- **Rich Text Editor:** Format message content with bold, italic, underline, alignment, lists, and links.
- **Send Email:** Send the message directly via SMTP.
- **Save as Draft:** Save unfinished messages and continue editing later.
- **Clear Content:** Clear the editor content.
- **Keyboard Shortcut:** Send messages using `Ctrl + Enter`.

### Compose Message Screenshot

![Compose New Message](MYAcademy_IdentityEmailProject/wwwroot/Images/createmessage.png)

### Inbox

Users can view and manage incoming emails through the inbox interface.

![Inbox](MYAcademy_IdentityEmailProject/wwwroot/Images/inbox.png)

### Sent Messages

Users can access messages they have sent.

![Sent Messages](MYAcademy_IdentityEmailProject/wwwroot/Images/send.png)

### Drafts

Messages that are not yet sent can be saved and managed as drafts.

![Drafts](MYAcademy_IdentityEmailProject/wwwroot/Images/draft.png)

### Starred Messages

Important messages can be marked as starred for quick access.

![Starred Messages](MYAcademy_IdentityEmailProject/wwwroot/Images/stars.png)

### Trash

Deleted messages can be managed from the trash. Users can restore messages or permanently delete them.

![Trash](MYAcademy_IdentityEmailProject/wwwroot/Images/trash.png)

---

## Account Management

### Notifications

Users can view notifications related to their accounts and email activities.

![Notifications](MYAcademy_IdentityEmailProject/wwwroot/Images/notification.png)

### Profile

Users can view and manage their personal account information.

![Profile](MYAcademy_IdentityEmailProject/wwwroot/Images/profil.png)

### Settings

Account-related settings can be managed through the settings page.

![Settings](MYAcademy_IdentityEmailProject/wwwroot/Images/settings.png)

---
### Custom Error Pages

The application includes custom error pages to provide a user-friendly experience when unexpected access or navigation issues occur.

- **401 – Unauthorized:** Handles unauthorized access situations.
- **403 – Forbidden:** Displays when access to a restricted resource is denied.
- **404 – Not Found:** Displays when the requested page or resource cannot be found.

These error pages are integrated into the ASP.NET Core error handling mechanism and are triggered automatically based on HTTP status codes.

| Error Code | Description |
| --- | --- |
| 401 | Unauthorized access |
| 403 | Forbidden access |
| 404 | Page or resource not found |

The custom error pages help improve usability by replacing default error responses with application-specific UI pages.

### Error Pages

| 401 Unauthorized | 403 Forbidden | 404 Not Found |
|---|---|---|
| ![401](MYAcademy_IdentityEmailProject/wwwroot/Images/401.png) | ![403](MYAcademy_IdentityEmailProject/wwwroot/Images/403.png) | ![404](MYAcademy_IdentityEmailProject/wwwroot/Images/404.png) |

## Features

### Authentication and Security

- User registration and login
- ASP.NET Core Identity integration
- Email verification
- Verification code-based authentication flows
- Forgot password functionality
- Secure password reset process
- Account and profile management

### Email Management

- Inbox management
- Sent messages
- Draft management
- Starred messages
- Trash management
- Email detail view
- Message creation
- Message deletion and restoration
- Message categorization

### User Interface

- Modern and responsive user interface
- Sidebar-based navigation
- Notification interface
- Profile management screens
- Account settings
- Organized email management layout

### Email Services

- SMTP-based email sending
- Email verification codes
- Password recovery email workflow

---

## Technologies Used

| Technology | Description |
|---|---|
| .NET 10 | Application development platform |
| ASP.NET Core MVC | Web application architecture |
| Razor Views | Dynamic UI rendering |
| ASP.NET Core Identity | Authentication and user management |
| Entity Framework Core 10 | ORM and database management |
| SQL Server | Relational database |
| SQL Server LocalDB | Local development database |
| MailKit | SMTP-based email communication |
| Bootstrap | Responsive UI framework |
| jQuery Validation | Client-side form validation |
| HTML5 | Web structure |
| CSS3 | Styling |
| JavaScript | Client-side interactions |

---

## Project Architecture

The application follows an MVC-based architecture with Entity Framework Core for database operations and ASP.NET Core Identity for user authentication and account management.

### Main Components

- **Controllers:** Handle application requests and application workflows.
- **Entities:** Represent application data models.
- **Context:** Contains the Entity Framework Core database context.
- **Models:** Contains view models and application models.
- **Views:** Razor-based UI pages.
- **ViewComponents:** Reusable UI components.
- **wwwroot:** Contains static assets such as CSS, JavaScript, images, libraries, and uploaded files.

---

## Project Structure

```text
MYAcademy_IdentityEmailProject/
│
├── Context/
│   └── EmailContext.cs
│
├── Controllers/
│   ├── AccountController.cs
│   ├── ErrorPagesController.cs
│   ├── HomeController.cs
│   ├── LoginController.cs
│   ├── MessageController.cs
│   ├── MessageLayout.cs
│   └── RegisterController.cs
│
├── Entities/
│   ├── AppUser.cs
│   ├── Category.cs
│   └── Message.cs
│
├── Migrations/
│
├── Models/
│
├── ViewComponents/
│
├── Views/
│   ├── Home/
│   ├── Login/
│   ├── Message/
│   ├── MessageLayout/
│   ├── Register/
│   └── Shared/
│
├── wwwroot/
│   ├── css/
│   ├── Images/
│   ├── js/
│   ├── lib/
│   ├── uploads/
│   └── favicon.ico
│
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── MYAcademy_IdentityEmailProject.csproj
```

---

## Requirements

Before running the project, make sure you have installed:

- .NET 10 SDK
- Visual Studio 2026 or another compatible .NET IDE
- SQL Server or SQL Server LocalDB
- SMTP-enabled email account
- Entity Framework Core CLI

If `dotnet-ef` is not installed, install it using:

```bash
dotnet tool install --global dotnet-ef
```

---

## Installation

### 1. Clone the Repository

```bash
git clone https://github.com/sefasubasi/MYAcademy_IdentityEmailProject.git
```

### 2. Navigate to the Project Directory

```bash
cd MYAcademy_IdentityEmailProject
```

### 3. Restore Dependencies

```bash
dotnet restore MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

### 4. Apply Database Migrations

```bash
dotnet ef database update --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

This command creates or updates the database according to the existing Entity Framework Core migrations.

### 5. Run the Application

```bash
dotnet run --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

Once the application is running, open the HTTPS URL displayed in the terminal.

---

## Database Configuration

The database connection is configured through the application's configuration system and the `EmailContext.cs` database context.

The default development configuration uses SQL Server LocalDB and the `IdentityEmailDb` database.

If you want to use another SQL Server instance, update the connection string according to your environment.

---

## Email Configuration

Mailora uses SMTP to send email verification codes and password recovery emails.

Email configuration values include:

| Configuration Key | Description |
|---|---|
| `EmailSettings:Host` | SMTP server hostname |
| `EmailSettings:Port` | SMTP port |
| `EmailSettings:SenderEmail` | Sender email address |
| `EmailSettings:Password` | SMTP or application password |
| `EmailSettings:SenderName` | Sender display name |

### Using User Secrets

For local development, sensitive email configuration values should be stored using User Secrets instead of hardcoding them in `appsettings.json`.

Initialize User Secrets:

```bash
dotnet user-secrets init --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

Configure SMTP settings:

```bash
dotnet user-secrets set "EmailSettings:Host" "smtp.gmail.com" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj

dotnet user-secrets set "EmailSettings:Port" "587" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj

dotnet user-secrets set "EmailSettings:SenderEmail" "your-email@example.com" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj

dotnet user-secrets set "EmailSettings:Password" "your-app-password" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj

dotnet user-secrets set "EmailSettings:SenderName" "Mailora Yönetim Paneli" --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

If you are using Gmail, use a Gmail App Password instead of your regular account password.

---

## Entity Framework Core Migrations

### Create a New Migration

```bash
dotnet ef migrations add MigrationName --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

### Apply Migrations

```bash
dotnet ef database update --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

### Remove the Last Migration

If the migration has not been applied to the database:

```bash
dotnet ef migrations remove --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

### Drop the Development Database

```bash
dotnet ef database drop --project MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj
```

> Warning: This command permanently deletes the database. Do not use it against production databases.

---

## Application Workflow

1. Users register by providing the required account information.
2. The application sends a verification code to the registered email address using SMTP.
3. Users complete the email verification process.
4. Verified users can log in to their accounts.
5. Users can receive, send, organize, star, and delete messages.
6. Messages can be saved as drafts and managed later.
7. Deleted messages can be restored or permanently removed from the trash.
8. Users can manage their profiles and account settings.
9. Users who forget their passwords can verify their identities and create new passwords.

---

## Publishing

To create a Release build:

```bash
dotnet publish MYAcademy_IdentityEmailProject/MYAcademy_IdentityEmailProject.csproj -c Release -o ./publish
```

Before deploying to production:

- Configure the production database connection.
- Configure SMTP credentials securely.
- Apply database migrations.
- Enable HTTPS.
- Ensure sensitive configuration values are not exposed.
- Configure appropriate error handling.

---

## Security Considerations

- Do not store SMTP passwords or other secrets directly in source code.
- Use User Secrets for local development.
- Use environment variables or a secure secret management system in production.
- Use HTTPS in production.
- Validate uploaded files and their sizes.
- Avoid exposing detailed exception information in production.
- Protect database credentials and user data.
- Use Gmail App Passwords when configuring Gmail SMTP.

---

## Future Improvements

Possible future improvements include:

- Advanced email search and filtering
- Improved email attachment management
- Rich text email editor
- Additional notification settings
- Enhanced email categorization
- More advanced security features
- Deployment to a cloud environment

---

## License

This project was developed for educational and personal development purposes.
