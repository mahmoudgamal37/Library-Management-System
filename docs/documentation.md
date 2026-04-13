# Library Management System (LMS)

## 1. Overview

The Library Management System (LMS) is designed to manage the core operations of a library, including books, authors, categories, members, loans, and fines.

The system ensures:

- Structured data organization
    
- Efficient borrowing and returning processes
    
- Automatic fine handling
    
- Clear relationships between entities
    

---

## 2. Core Features

- Manage books with authors and categories
    
- Register and manage members
    
- Track borrowing and returning operations
    
- Automatically calculate fines for overdue books
    
- Control member status (Active / Suspended)
    

---

## 3. System Rules (Business Logic)

### Borrowing

- A member can borrow multiple books
    
- Each loan has a `LoanDate` and a calculated `DueDate`
    
- A book cannot be borrowed if `AvailableCopies = 0`
    

### Returning

- When a book is returned:
    
    - If within due date → no fine
        
    - If overdue → fine is created
        

### Fines

- A fine is generated only if:
    
    - The return date exceeds the due date
        
- Each loan can have **at most one fine**
    
- A fine must be paid to keep member Active
    

### Member Status

- Active → allowed to borrow
    
- Suspended → cannot borrow until fines are paid
    

---

# 4. Entities Design

## 4.1 Book

Represents a physical or digital book in the library.

### Attributes

- Id (Primary Key)
    
- Title (MaxLength: 50)
    
- Price (decimal: 6 digits total, 2 after decimal)
    
- PublicationYear (>= 1950)
    
- AvailableCopies (<= TotalCopies)
    
- TotalCopies
    

### Foreign Keys

- AuthorId
    
- CategoryId
    

### Relationships

- Many Books → One Author
    
- Many Books → One Category
    
- One Book → Many Loans
    

---

## 4.2 Category

Represents a classification for books.

### Attributes

- Id (Primary Key)
    
- Title (MaxLength: 50)
    
- Description (MaxLength: 100)
    

### Relationships

- One Category → Many Books
    

---

## 4.3 Author

Represents a book writer.

### Attributes

- Id (Primary Key)
    
- FirstName (MaxLength: 20)
    
- LastName (MaxLength: 20)
    
- DateOfBirth
    

### Relationships

- One Author → Many Books
    

---

## 4.4 Member

Represents a registered user in the system.

### Attributes

- Id (Primary Key)
    
- Name (MaxLength: 50)
    
- Email (MaxLength: 100, valid format)
    
- PhoneNumber (MaxLength: 11, Egyptian format)
    
- Address (MaxLength: 100)
    
- MembershipDate (Default: current date)
    
- Status (Enum: Active, Suspended)
    

### Relationships

- One Member → Many Loans
    

---

## 4.5 Loan

Represents a borrowing transaction.

### Attributes

- Id (Primary Key)
    
- LoanDate (Default: current date)
    
- DueDate
    
- ReturnDate (nullable)
    
- Status (Enum: Borrowed, Returned, Overdue)
    

### Foreign Keys

- MemberId
    
- BookId
    

### Relationships

- Many Loans → One Member
    
- Many Loans → One Book
    
- One Loan → One Fine (optional)
    

---

## 4.6 Fine

Represents penalties for overdue or damaged books.

### Attributes

- Id (Primary Key)
    
- Amount (decimal: 6 digits total, 2 after decimal)
    
- IssuedDate (Default: current date)
    
- PaidDate (nullable)
    
- Status (Enum: Pending, Paid)
    

### Foreign Keys

- LoanId
    

### Relationships

- One Fine → One Loan
    

---

# 5. Database Design Notes

## Tables

- Authors
    
- Categories
    
- Books
    
- Members
    
- Loans
    
- Fines
    

## Important Constraints

- Book must belong to exactly one Author and one Category
    
- Loan must belong to exactly one Member and one Book
    
- Fine must belong to exactly one Loan
    
- AvailableCopies must never exceed TotalCopies
    

---

# 6. Enums

## LoanStatus

- Borrowed
    
- Returned
    
- Overdue
    

## MemberStatus

- Active
    
- Suspended
    

## FineStatus

- Pending
    
- Paid
    

---

# 7. Data Seeding

Initial data is provided for:

- Authors
    
- Categories
    
- Books
    
- Members
    

This data is used for testing and development.

---

# 8. Sample Operations

## 1. Retrieve Books with Details

Get:

- Book Title
    
- Category Title
    
- Author Full Name  
    Condition:
    
- Price > 300
    

---

## 2. Retrieve Authors with Their Books

Return all authors with their related books (if any).

---

## 3. Borrow Book

- MemberId = 1 borrows BookId = 2
    
- LoanDate = today
    
- DueDate = today + 5 days
    

---

## 4. Return Book

- After 10 days → system marks as overdue
    
- Fine is generated automatically
    

---

## 5. Active Loans

Retrieve all members who have loans where:

- Status != Returned
    

---

# 9. Implementation Notes (EF Core)

- Use Fluent API for relationships
    
- Use Enum conversion to string
    
- Use Constraints (HasMaxLength, HasCheckConstraint)
    
- Separate Configurations per entity
    
- Apply configurations using:  
    ApplyConfigurationsFromAssembly()
    

---

# 10. Folder Structure 

LibraryManagementSystemLMS/  
│  
├── Core/  
│ ├── Entities/  
│ │ ├── Author.cs  
│ │ ├── Book.cs  
│ │ ├── Category.cs  
│ │ ├── Member.cs  
│ │ ├── Loan.cs  
│ │ ├── Fine.cs  
│ │ └── BaseEntity.cs (optional)  
│ │  
│ └── Enums/  
│ ├── LoanStatus.cs  
│ ├── MemberStatus.cs  
│ └── FineStatus.cs  
│  
├── Infrastructure/  
│ └── Data/  
│ ├── Configurations/  
│ │ ├── AuthorConfiguration.cs  
│ │ ├── BookConfiguration.cs  
│ │ ├── CategoryConfiguration.cs  
│ │ ├── MemberConfiguration.cs  
│ │ ├── LoanConfiguration.cs  
│ │ └── FineConfiguration.cs  
│ │  
│ ├── Seeding/  
│ │ └── DataSeeder.cs  
│ │  
│ ├── Migrations/  
│ │ └── (auto generated files)  
│ │  
│ └── LibraryDbContext.cs  
│  
├── docs/  
│ ├── documentation.md  
│ ├── class-diagram.png  
│ ├── erd.png  
│ └── schema.png  
│  
├── Application/ (optional)  
│ └── Services/  
│ └── (business logic if needed)  
│  
└── Program.cs (or API project if exists)

---