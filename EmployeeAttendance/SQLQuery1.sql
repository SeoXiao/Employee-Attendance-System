Select * From users

CREATE TABLE employees
(
	id INT PRIMARY KEY IDENTITY (1,1),
	employeeID VARCHAR (MAX) NULL,
	last_name VARCHAR (MAX) NULL,
	first_name VARCHAR (MAX) NULL,
	middle_name VARCHAR (MAX) NULL,
	email VARCHAR (MAX) NULL,
	birthday DATE NULL,
	position VARCHAR (MAX) NULL,
	status  VARCHAR (MAX) NULL,
)

Select * FROM employees