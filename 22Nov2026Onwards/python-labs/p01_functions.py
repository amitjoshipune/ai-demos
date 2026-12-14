# p01 — functions. C# cousin: static method in Program.
# Run: python3 p01_functions.py

def add(a,b):
    return a + b

def greet(name, city="Pune"):
    # default arg  ~ optional parameter
    return f"{name} from {city}"

print(add(45,78))
print(greet("Amit Joshi"))