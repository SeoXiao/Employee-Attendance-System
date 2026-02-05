SELECT * FROM users

CREATE TABLE leave
(
   ID INT PRIMARY KEY IDENTITY(1,1),
   EmployeeID VARCHAR(MAX) NULL,
   Day DATE NUll,
   Approved VARCHAR(MAX) NULL,
   ApprovedDate VARCHAR NULL,
   Active VARCHAR NULL
)

SELECT * FROM leave