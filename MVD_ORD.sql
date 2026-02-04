CREATE DATABASE MVD_ORD;
GO
USE MVD_ORD;
GO
CREATE TABLE Cases (
    CaseID INT PRIMARY KEY IDENTITY(1,1),
    CaseNumber VARCHAR(50) NOT NULL,
    CaseType VARCHAR(100),
    CaseStatus VARCHAR(50),
    Description TEXT,
    OpenDate DATETIME,
    CloseDate DATETIME
);
CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY IDENTITY(1,1),
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Position VARCHAR(100),
    Department VARCHAR(100),
    PhoneNumber VARCHAR(20),
    Email VARCHAR(100)
);
CREATE TABLE Figures (
    FigureID INT PRIMARY KEY IDENTITY(1,1),
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    RoleInCase VARCHAR(100),
    CaseID INT,
    FOREIGN KEY (CaseID) REFERENCES Cases(CaseID)
);
CREATE TABLE Events (
    EventID INT PRIMARY KEY IDENTITY(1,1),
    EventDate DATETIME,
    EventDescription TEXT,
    CaseID INT,
    EmployeeID INT,
    FOREIGN KEY (CaseID) REFERENCES Cases(CaseID),
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
);
CREATE TABLE EmployeeCaseAssignments (
    EmployeeCaseID INT PRIMARY KEY IDENTITY(1,1),
    EmployeeID INT,
    CaseID INT,
    RoleInCase VARCHAR(100),
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    FOREIGN KEY (CaseID) REFERENCES Cases(CaseID)
);
CREATE TABLE Documents (
    DocumentID INT PRIMARY KEY IDENTITY(1,1),
    CaseID INT,
    DocumentType VARCHAR(100),
    FilePath VARCHAR(255),
    UploadDate DATETIME,
    FOREIGN KEY (CaseID) REFERENCES Cases(CaseID)
);
CREATE TABLE ActionLogs (
    LogID INT PRIMARY KEY IDENTITY(1,1),
    ActionDate DATETIME,
    ActionDescription TEXT,
    EmployeeID INT,
    CaseID INT,
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    FOREIGN KEY (CaseID) REFERENCES Cases(CaseID)
);