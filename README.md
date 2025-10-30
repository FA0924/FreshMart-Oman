### **Entity Details from ER Diagram**

### **1. Suppliers Entity**

**Attributes:**

- ✅ **SupplierID** (Primary Key)
- ✅ Name
- ✅ ContactPerson
- ✅ Phone (Multivalued)
- ✅ Email
- ✅ **{Address}** (Composite Attribute)
    - city
    - street

**Notes:**

- Address is modeled as composite attribute
- phone is multivalued because the supplier could have more than one phone

---

### **2. Product Entity**

**Attributes:**

- ✅ **ProductID** (Primary Key)
- ✅ Name
- ✅ UnitPrice
- ✅ QuantityInStock
- ✅ **{Category}** (Multi-valued)
- ✅ **/IsLowStock/** (Derived)
- ✅ SupplierID (Foreign Key - shown via "Supplies" relationship)

**Derived Attribute:**

- **IsLowStock** = QuantityInStock < 10

**Notes:**

- Category is multi-valued because it has more than a type
- IsLowStock is marked as derived because it needs

---

### **3. Customers Entity**

**Attributes:**

- ✅ **CustomerID** (Primary Key - underlined)
- ✅ Name
- ✅ Email
- ✅ Phone
- ✅ **{MembershipLevel}** (Multi-valued)
- ✅ **/Points/** (Derived)

**Composite Attribute:**

- **MembershipLevel** contains: Regular, Silver, Gold (shown separately)

**Derived Attribute:**

- **Points** = SUM(Purchase amounts × Multiplier based on membership level)

---

### **4. Sales(Orders) Entity**

**Attributes:**

- ✅ **SaleID** (Primary Key - underlined)
- ✅ Date
- ✅ PaymentType (Multivalued)
- ✅ **/TotalAmount/** (Derived)
- ✅ **/VAT(5%)/** (Derived)
- ✅ CustomerID (Foreign Key - shown via "makes" relationship)

**Derived Attributes:**

- **VAT(5%)** = Subtotal × 0.05
- **TotalAmount** = Subtotal + VAT

---

### **5. SaleDetails Entity** (Linking Table)

**Attributes:**

- ✅ **SaleDetailID** (Primary Key)
- ✅ QuantitySold
- ✅ **/Subtotal/** (Derived)
- ✅ SaleID (Foreign Key - shown via "contains" relationship)
- ✅ ProductID (Foreign Key - shown via "appears in" relationship)

**Derived Attribute:**

- **Subtotal** = QuantitySold × Product.UnitPrice

## 🗄️ **RELATIONAL SCHEMA ANALYSIS**

### **Tables (5 Total + 3 Weak/Dependent Tables)**

**TABLE 1: Supplier**

- Address composite attribute expanded into City and Street columns
- All attributes from ER diagram present

**TABLE 2: Product**

- IsLowStock included (derived attribute stored or computed)
- "Dairy" appears as separate column (unclear purpose - may be redundant with Category)
- SupplierID as Foreign Key

**TABLE 3: Customer**

- MembershipLevel NOT shown in this table
- Points included (derived but stored)
- Simpler structure than ER diagram suggests

**TABLE 4: Sales**

- All attributes from ER diagram
- CustomerID as Foreign Key

**TABLE 5: Sale Details**

- Classic linking table structure
- Both foreign keys present
- Subtotal included (derived but stored)

### **WEAK/DEPENDENT TABLES**

**TABLE 6: Category** 

NOTES:

- some team members agreed this should have been a composite therefore whatever is inside it goes into the product table, however the majority thought it should be a multivalue attribute because “it has multiple values”

**TABLE 7: Membership Level**

**Purpose:** Stores membership level values, **Type:** Reference/lookup table or history tracker

NOTES:

- same note as the previous one, with “silver, gold, regular” being in the customer table.
- This suggests MembershipLevel is stored separately from Customer table

WHY WE DID IT THIS WAY

- Could be for tracking membership history (customer upgrades over time)
- Or could be a lookup table for valid membership values

**TABLE 8: PaymentType**
**Purpose:** Stores payment method details, **Type:**

Dependent table for payment information

NOTES:

- same note as the previous one, with “Cash, Card, Epayment” being in the customer table.

WHY WE DID IT THIS WAY:

- Allows multiple payment methods per sale (split payments)
- More flexible than single PaymentType column in Sales

**TABLE 9: Phone**

**Purpose:** Stores multiple phone numbers, **Type:** Multi-valued attribute table

WHY WE DID IT THIS WAY:

- Allows suppliers and customers to have multiple phone numbers
- Flexible design for contact information
