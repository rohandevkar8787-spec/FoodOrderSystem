# 🍔 FoodOrderSystem – Online Food Ordering System

A web-based application developed using **ASP.NET Core MVC** that allows users to explore food items, browse menus, and place food orders through an online platform. The system provides a convenient food ordering experience while allowing administrators to manage food items, customer orders, and application activities.

---

## 🚀 Features

### 👤 User Features

- **User Registration & Login** – Create an account and securely access the application.
- **User Profile Management** – View and manage personal information.
- **Browse Food Items** – Explore available food items and menus.
- **View Food Details** – Check food information and pricing.
- **Add to Cart** – Add selected food items to the shopping cart.
- **Manage Cart** – Update quantities and remove food items.
- **Place Orders** – Submit food orders through the application.
- **Order Management** – View order details and order history.
- **Responsive Interface** – Access the application through a user-friendly interface.

### 🛠️ Admin Features

- **Admin Login** – Secure access to administrative functionality.
- **Admin Dashboard** – Manage application activities.
- **Food Management** – Add, view, update, and delete food items.
- **Category Management** – Organize food items by categories.
- **Order Management** – View and manage customer orders.
- **Customer Management** – Access registered customer information.
- **Order Status Management** – Manage order processing statuses.

---

## 💻 Technologies Used

| Category             | Technologies                       |
| -------------------- | ---------------------------------- |
| Programming Language | C#                                 |
| Backend Framework    | ASP.NET Core MVC                   |
| Frontend             | HTML5, CSS3, Bootstrap             |
| Scripting            | JavaScript                         |
| Database             | Microsoft SQL Server               |
| ORM                  | Entity Framework Core              |
| Development Tools    | Visual Studio / Visual Studio Code |
| Version Control      | Git, GitHub                        |

---

## 📂 Project Structure

```text
FoodOrderSystem/
│
├── Controllers/
│   ├── HomeController.cs
│   └── [Other Controllers]
│
├── Models/
│   └── [Application Models]
│
├── Views/
│   ├── Home/
│   ├── Shared/
│   └── [Other Views]
│
├── Data/
│   └── [Database Context]
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   ├── images/
│   └── lib/
│
├── Properties/
│   └── launchSettings.json
│
├── appsettings.json
├── Program.cs
└── FoodOrderSystem.csproj
```

*Note: Update the folder and file names according to your actual project structure.*

---

## 🗄️ Database Management

The application uses Microsoft SQL Server with Entity Framework Core for database operations.

### Main Database Entities

The following are typical entities for an online food ordering application. Adjust them according to your actual database models.

**1. User / Customer**

Stores customer account and profile information.

- User ID
- Full Name
- Email
- Contact Number
- Address
- Password

**2. Food / Product**

Stores food item information.

- Food ID
- Food Name
- Category
- Description
- Price
- Image
- Availability Status

**3. Category**

Stores food category information.

- Category ID
- Category Name
- Description

**4. Cart**

Stores selected food items before ordering.

- Cart ID
- User ID
- Food ID
- Quantity
- Total Price

**5. Order**

Stores customer order information.

- Order ID
- User ID
- Order Date
- Total Amount
- Delivery Address
- Order Status

**6. Order Details**

Stores individual food items associated with an order.

- Order Detail ID
- Order ID
- Food ID
- Quantity
- Item Price
- Subtotal

---

## ⚙️ Installation and Setup

Follow these steps to run the project on your local machine.

### Prerequisites

Install the following software:

- .NET SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio or Visual Studio Code
- Git (optional, for cloning the repository)

### Step 1: Clone the Repository

```bash
git clone https://github.com/rohandevkar8787-spec/FoodOrderSystem.git
```

Navigate to the project directory:

```bash
cd FoodOrderSystem
```

### Step 2: Open the Project

Open the `FoodOrderSystem.csproj` file or project folder using Visual Studio or Visual Studio Code.

### Step 3: Configure Database

Open `appsettings.json` and update the SQL Server connection string according to your local database configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=FoodOrderDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

*Use the actual connection string key and database name from your project.*

### Step 4: Restore NuGet Packages

```bash
dotnet restore
```

### Step 5: Apply Database Migrations

If Entity Framework Core migrations are configured:

```bash
dotnet ef database update
```

### Step 6: Build the Project

```bash
dotnet build
```

### Step 7: Run the Application

```bash
dotnet run
```

### Step 8: Open the Application

Open the localhost URL displayed in the terminal in your web browser.

Example:

```text
https://localhost:7000/
```

The application should now be accessible locally.

---

## 🔐 User Roles

### Customer

- Register and log in.
- Browse available food items.
- View food details and prices.
- Add items to the shopping cart.
- Manage cart items.
- Place food orders.
- View order history.

### Admin

- Access the admin dashboard.
- Manage food items.
- Manage food categories.
- View customer information.
- Manage customer orders.
- Update order statuses.

---

## 🔄 Application Workflow

```text
              Start
                |
                v
         Open Application
                |
                v
          User Registration
                |
                v
              Login
                |
                v
         Browse Food Items
                |
                v
          Select Food Items
                |
                v
            Add to Cart
                |
                v
          Review Cart Items
                |
                v
            Place Order
                |
                v
          Order Processing
                |
                v
          Order Management
                |
                v
               End
```

---

## 📸 Screenshots

Add screenshots of your actual application to a `screenshots/` folder in the repository.

Suggested screenshots:

- Home Page
- User Registration Page
- User Login Page
- Food Menu Page
- Food Details Page
- Shopping Cart Page
- Checkout / Order Page
- Customer Order History
- Admin Dashboard
- Food Management Page
- Order Management Page

Example Markdown for displaying a screenshot:

```markdown
![Home Page](screenshots/home.png)
```

---

## 🎯 Future Enhancements

- Online payment gateway integration.
- Order tracking functionality.
- Email and SMS order notifications.
- Food search and filtering.
- Customer ratings and reviews.
- Wishlist functionality.
- Restaurant and delivery management.
- Improved mobile responsiveness.
- Sales reports and dashboard analytics.

---

## 🔒 Security Considerations

- Use secure authentication and authorization.
- Store passwords using appropriate password hashing.
- Validate user inputs on the server side.
- Apply role-based access controls.
- Protect forms against CSRF attacks.
- Validate uploaded images and files.
- Store database credentials and secrets securely.
- Avoid committing sensitive configuration details to GitHub.

---

## 👨‍💻 Developer

**Rohan Devkar**

🎓 Education: BCA Graduate | MCA Pursuing

💻 Aspiring Software Developer

**Technical Skills**

- C# | ASP.NET Core MVC
- SQL | Microsoft SQL Servernot&#x20;
- HTML | CSS | Bootstrap | JavaScript
- Git | GitHub

### Connect With Me

- **GitHub:** [rohandevkar8787-spec](https://github.com/rohandevkar8787-spec)
- **Project Repository:** [FoodOrderSystem](https://github.com/rohandevkar8787-spec/FoodOrderSystem)
- **LinkedIn:** [Rohan Devkar](YOUR_LINKEDIN_PROFILE_URL)

---

## 📄 License

This project is developed for educational, academic, and portfolio purposes.

If you intend to distribute or reuse the project, consider adding an appropriate open-source license.

---

⭐ If you find this project useful, please consider starring the repository!

**Built with ASP.NET Core MVC to make online food ordering simple and convenient.**
