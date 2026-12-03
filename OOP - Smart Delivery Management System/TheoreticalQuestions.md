# OOP 01 - Smart Delivery Management System

## Part 01: Theoretical Questions

### Question 1

Consider the following code:

```csharp
public struct DeliveryAddress
{
    public string City;
    public string Street;
}

public class Customer
{
    public string Name;
}

```

**a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified ?**

When we copy a `DeliveryAddress` variable, it copies the values because it is a `struct`, creating two separate copies in different locations in memory. Therefore, any changes made to the copy will **not** affect the first variable.

**b) What happens when a Customer variable is copied into another variable and one variable modifies the object ?**

If one of the variables modifies the object, the value in the other variable will change because the class is a reference type, and both variables will be pointing to the same memory location in the heap.

---



---

### Question 2

Consider the following struct:

```csharp
public struct Shipment
{
        public string 
    Description; public
    double Weight; public
    decimal DeliveryFee;
}
```

**a) Identify at least three problems with this design from an encapsulation perspective ?**

* No Data Validation
* No Access Control
* Code Dependency

**b) How can private fields and public properties improve this design ?**

* It will rely on the property name instead of the variable names, so the dependency will decrease.

* I’ll be able to set the access for reading and writing.

* I’ll be able to put conditions and modify the value that goes in and do validation on it.
