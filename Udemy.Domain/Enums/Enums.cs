using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Udemy.Domain.Enums
{
    public enum PaymentMethodType
    {
        Card,            
        PayPal,         
        BankTransfer,            
        VodafoneCash,    
        EtisalatCash,    
        WePay,           
        OrangeMoney,     
                  
    }

    public enum PaymentStatus
    {
        Pending,        
        Completed,      
        Failed,         
        Cancelled,      
          
    }
    public enum LevelType
    {
        Beginner,    
        Intermediate,  
        Advanced      
    }
    public enum QuestionType
    {
        MultipleChoice,   
        TrueFalse,        
        FillInTheBlank,   
        Ordering,         
       
    }




}
