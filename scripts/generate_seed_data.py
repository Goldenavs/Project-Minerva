import csv
import json
import uuid
import random
from datetime import datetime, timedelta
import urllib.request
import os

SEED_DIR = "ASI.Basecode.WebApp/SeedData"
os.makedirs(SEED_DIR, exist_ok=True)

# Configurations
NUM_MEMBERS = 100
NUM_BOOKS = 200
COPIES_PER_BOOK = 3
TOTAL_LOANS = 2000
MEMBER_PASSWORD_HASH = "$2a$11$pw4yJXIxNdXrp84zV3bSJe/Fe8IRIis30wMPkHNVK3y/jZSRLo4Tq" # 'member123'

# Date range: past 6 months
end_date = datetime.utcnow()
start_date = end_date - timedelta(days=180)

def random_date(start, end):
    delta = end - start
    random_days = random.randrange(delta.days)
    random_seconds = random.randrange(24*60*60)
    return start + timedelta(days=random_days, seconds=random_seconds)

def format_date(dt):
    return dt.strftime('%Y-%m-%d %H:%M:%S')

# 1. Generate Users
print("Generating users...")
users = []
user_ids = []
first_names = ["James", "Mary", "John", "Patricia", "Robert", "Jennifer", "Michael", "Linda", "William", "Elizabeth", "David", "Barbara", "Richard", "Susan", "Joseph", "Jessica", "Thomas", "Sarah", "Charles", "Karen", "Christopher", "Nancy", "Daniel", "Lisa", "Matthew", "Betty", "Anthony", "Margaret", "Mark", "Sandra"]
last_names = ["Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson", "Thomas", "Taylor", "Moore", "Jackson", "Martin", "Lee", "Perez", "Thompson", "White", "Harris", "Sanchez", "Clark", "Ramirez", "Lewis", "Robinson"]

for i in range(NUM_MEMBERS):
    uid = str(uuid.uuid4())
    user_ids.append(uid)
    fn = random.choice(first_names)
    ln = random.choice(last_names)
    email = f"{fn.lower()}.{ln.lower()}{i}@example.com"
    created_at = random_date(start_date - timedelta(days=365), start_date)
    users.append({
        "Id": uid,
        "FirstName": fn,
        "LastName": ln,
        "Email": email,
        "PasswordHash": MEMBER_PASSWORD_HASH,
        "PhoneNumber": f"555-{random.randint(1000, 9999)}",
        "Address": f"{random.randint(100, 9999)} Main St, Cityville",
        "Role": 0, # Member
        "IsActive": 1,
        "IsEmailVerified": 1,
        "FailedLoginCount": 0,
        "CreatedAt": format_date(created_at),
        "UpdatedAt": format_date(created_at),
        "LastLoginAt": format_date(random_date(start_date, end_date))
    })

with open(f"{SEED_DIR}/users.csv", "w", newline="", encoding="utf-8") as f:
    writer = csv.DictWriter(f, fieldnames=users[0].keys())
    writer.writeheader()
    writer.writerows(users)

# 2. Fetch and Generate Books
print("Fetching real books from OpenLibrary API...")
books = []
book_ids = [] # 1-based index
try:
    req = urllib.request.Request(
        "http://openlibrary.org/search.json?q=bestseller&limit=300",
        headers={'User-Agent': 'Mozilla/5.0'}
    )
    with urllib.request.urlopen(req) as response:
        data = json.loads(response.read().decode())
        
        book_id_counter = 1
        for doc in data.get("docs", []):
            if book_id_counter > NUM_BOOKS: break
            
            title = doc.get("title", "Unknown Title")
            author = doc.get("author_name", ["Unknown Author"])[0]
            isbn = doc.get("isbn", [""])[0] if doc.get("isbn") else ""
            pub_year = doc.get("first_publish_year", "")
            publisher = doc.get("publisher", [""])[0] if doc.get("publisher") else ""
            cover_i = doc.get("cover_i")
            
            cover_url = f"https://covers.openlibrary.org/b/id/{cover_i}-L.jpg" if cover_i else ""
            
            books.append({
                "Id": book_id_counter,
                "GenreId": random.randint(1, 12),
                "Title": title,
                "Author": author,
                "ISBN": isbn[:20], # Truncate if too long
                "Edition": "1st",
                "Publisher": publisher[:50],
                "PublicationYear": pub_year,
                "Description": f"A great book by {author}.",
                "CoverImageURL": cover_url,
                "ReplacementPrice": round(random.uniform(20.0, 150.0), 2),
                "IsDeleted": 0,
                "CreatedAt": format_date(start_date),
                "UpdatedAt": format_date(start_date)
            })
            book_ids.append(book_id_counter)
            book_id_counter += 1
            
except Exception as e:
    print(f"Failed to fetch books: {e}")
    # Fallback to dummy data
    for i in range(1, NUM_BOOKS + 1):
        books.append({
            "Id": i, "GenreId": random.randint(1, 12), "Title": f"Book Title {i}",
            "Author": "Author Name", "ISBN": f"123456789{i}", "Edition": "1st",
            "Publisher": "Publisher Inc", "PublicationYear": 2020,
            "Description": "Dummy description", "CoverImageURL": "",
            "ReplacementPrice": 50.0, "IsDeleted": 0,
            "CreatedAt": format_date(start_date), "UpdatedAt": format_date(start_date)
        })
        book_ids.append(i)

with open(f"{SEED_DIR}/books.csv", "w", newline="", encoding="utf-8") as f:
    writer = csv.DictWriter(f, fieldnames=books[0].keys())
    writer.writeheader()
    writer.writerows(books)

# 3. Generate Book Copies
print("Generating book copies...")
copies = []
copy_ids = []
for book_id in book_ids:
    for c in range(COPIES_PER_BOOK):
        uid = str(uuid.uuid4())
        copy_ids.append(uid)
        copies.append({
            "Id": uid,
            "BookId": book_id,
            "AccessionNumber": f"ACC-{book_id:04d}-{c+1:02d}",
            "Status": 0, # Will update based on loans later
            "ConditionRemarks": "Good condition",
            "IsDeleted": 0,
            "CreatedAt": format_date(start_date),
            "UpdatedAt": format_date(start_date)
        })

# Map for quick access
copies_dict = {c["Id"]: c for c in copies}

# 4. Generate Loans & Fines
print("Generating loans and fines...")
loans = []
fines = []
reviews = []

# Distribution: 80% Returned, 10% Active, 8% Overdue, 2% Lost
# LoanStatus: 0 = Active, 1 = Returned, 2 = Overdue, 3 = Lost
# To distribute copies, we ensure currently active/overdue/lost don't overlap on the same copy
available_copies = list(copy_ids)

for i in range(TOTAL_LOANS):
    loan_id = str(uuid.uuid4())
    user_id = random.choice(user_ids)
    
    rand_val = random.random()
    if rand_val < 0.8:
        # Returned
        copy_id = random.choice(copy_ids) # Can be any copy, since it's returned
        borrow_date = random_date(start_date, end_date - timedelta(days=15))
        due_date = borrow_date + timedelta(days=14)
        
        # 90% returned on time, 10% returned late
        if random.random() < 0.9:
            return_date = random_date(borrow_date + timedelta(days=1), due_date)
            status = 1 # Returned
        else:
            return_date = random_date(due_date + timedelta(days=1), due_date + timedelta(days=10))
            status = 1 # Returned
            # Has fine (Paid)
            days_late = (return_date - due_date).days
            fines.append({
                "Id": str(uuid.uuid4()), "UserId": user_id, "LoanId": loan_id,
                "Amount": days_late * 10.0, "FineType": 0, "Status": 1, # Paid
                "CreatedAt": format_date(due_date), "UpdatedAt": format_date(return_date),
                "PaidAt": format_date(return_date)
            })
            
        loans.append({
            "Id": loan_id, "UserId": user_id, "BookCopyId": copy_id,
            "BorrowDate": format_date(borrow_date), "DueDate": format_date(due_date),
            "ReturnDate": format_date(return_date), "RenewalCount": random.randint(0, 1),
            "Status": status, "ReminderStatus": 0,
            "CreatedAt": format_date(borrow_date), "UpdatedAt": format_date(return_date)
        })
        
        # 20% chance to leave a review
        if random.random() < 0.2:
            reviews.append({
                "Id": str(uuid.uuid4()), "UserId": user_id, "BookId": copies_dict[copy_id]["BookId"],
                "Rating": random.randint(3, 5), "Comment": "Good read!",
                "CreatedAt": format_date(return_date)
            })

    elif rand_val < 0.9:
        # Active
        if not available_copies: continue
        copy_id = available_copies.pop()
        copies_dict[copy_id]["Status"] = 1 # Unavailable
        
        borrow_date = random_date(end_date - timedelta(days=10), end_date)
        due_date = borrow_date + timedelta(days=14)
        
        loans.append({
            "Id": loan_id, "UserId": user_id, "BookCopyId": copy_id,
            "BorrowDate": format_date(borrow_date), "DueDate": format_date(due_date),
            "ReturnDate": "", "RenewalCount": 0,
            "Status": 0, "ReminderStatus": 0,
            "CreatedAt": format_date(borrow_date), "UpdatedAt": format_date(borrow_date)
        })
    elif rand_val < 0.98:
        # Overdue
        if not available_copies: continue
        copy_id = available_copies.pop()
        copies_dict[copy_id]["Status"] = 1 # Unavailable
        
        borrow_date = random_date(end_date - timedelta(days=40), end_date - timedelta(days=15))
        due_date = borrow_date + timedelta(days=14)
        
        loans.append({
            "Id": loan_id, "UserId": user_id, "BookCopyId": copy_id,
            "BorrowDate": format_date(borrow_date), "DueDate": format_date(due_date),
            "ReturnDate": "", "RenewalCount": 0,
            "Status": 2, "ReminderStatus": 2, # Overdue
            "CreatedAt": format_date(borrow_date), "UpdatedAt": format_date(end_date)
        })
        
        days_late = (end_date - due_date).days
        fines.append({
            "Id": str(uuid.uuid4()), "UserId": user_id, "LoanId": loan_id,
            "Amount": min(days_late * 10.0, 500.0), "FineType": 0, "Status": 0, # Unpaid
            "CreatedAt": format_date(due_date), "UpdatedAt": format_date(end_date),
            "PaidAt": ""
        })
    else:
        # Lost
        if not available_copies: continue
        copy_id = available_copies.pop()
        copies_dict[copy_id]["Status"] = 1 # Unavailable
        
        borrow_date = random_date(start_date, end_date - timedelta(days=30))
        due_date = borrow_date + timedelta(days=14)
        
        loans.append({
            "Id": loan_id, "UserId": user_id, "BookCopyId": copy_id,
            "BorrowDate": format_date(borrow_date), "DueDate": format_date(due_date),
            "ReturnDate": "", "RenewalCount": 0,
            "Status": 3, "ReminderStatus": 0,
            "CreatedAt": format_date(borrow_date), "UpdatedAt": format_date(due_date + timedelta(days=10))
        })
        
        fines.append({
            "Id": str(uuid.uuid4()), "UserId": user_id, "LoanId": loan_id,
            "Amount": 150.0, "FineType": 1, "Status": 0, # LostBook, Unpaid
            "CreatedAt": format_date(due_date + timedelta(days=10)), "UpdatedAt": format_date(due_date + timedelta(days=10)),
            "PaidAt": ""
        })

# Write Copies (now updated with status)
with open(f"{SEED_DIR}/bookcopies.csv", "w", newline="", encoding="utf-8") as f:
    writer = csv.DictWriter(f, fieldnames=copies[0].keys())
    writer.writeheader()
    writer.writerows(copies)

# Write Loans
with open(f"{SEED_DIR}/loans.csv", "w", newline="", encoding="utf-8") as f:
    writer = csv.DictWriter(f, fieldnames=loans[0].keys())
    writer.writeheader()
    writer.writerows(loans)

# Write Fines
if fines:
    with open(f"{SEED_DIR}/fines.csv", "w", newline="", encoding="utf-8") as f:
        writer = csv.DictWriter(f, fieldnames=fines[0].keys())
        writer.writeheader()
        writer.writerows(fines)

# Write Reviews
if reviews:
    with open(f"{SEED_DIR}/reviews.csv", "w", newline="", encoding="utf-8") as f:
        writer = csv.DictWriter(f, fieldnames=reviews[0].keys())
        writer.writeheader()
        writer.writerows(reviews)

print("Seed data generated successfully in SeedData/ directory.")
