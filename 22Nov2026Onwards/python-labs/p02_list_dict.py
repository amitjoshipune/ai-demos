# p02 — list and dict. C# cousin: List<T> and Dictionary<TKey,TValue>.
# Run: python3 p02_list_dict.py

skills = ["C#", "Azure","Angular", "MS SQL Server"]# list  ~ List<string>
skills.append("RAG") # ~ Add

print("count:", len(skills))
print("first:" , skills[0])
print("last:",skills[len(skills)-1])
print("last using -1 index:",skills[-1])