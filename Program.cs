namespace GNET_C_BASICS06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            // What is the difference between a class and a struct?
            // Class: A reference type.It stores a reference to the object in memory.When we assign it to another variable, both variables can refer to the same object.
            //Struct: A value type.When we assign it to another variable, a copy of the value is created.
            //Why are classes more suitable than structs for large applications?
            //Classes are more suitable for large applications because they support inheritance,
            //polymorphism, and reference-based relationships, making code easier to organize, reuse, and maintain.
            #endregion
            #region Question 2 
            //a) Which class is the parent class? 
            //Shipment
            //b) Which class is the child class?
            //ExpressShipment
            //c) What members are inherited by ExpressShipment? 
            // TrackingCode property.
            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //Inheritance promotes code reusability, reduces code duplication,
            //and makes the code easier to maintain and modify.
            #endregion

        }
    }
}
