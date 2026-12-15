# p02 — list and dict. C# cousin: List<T> and Dictionary<TKey,TValue>.
# Run: python3 p02_list_dict.py

skills = ["C#", "Azure","Angular", "MS SQL Server"]# list  ~ List<string>
skills.append("RAG") # ~ Add

print("count:", len(skills))
print("first:" , skills[0])
print("last:",skills[len(skills)-1])
print("last using -1 index:",skills[-1])

for s in skills:
    print(f" skill: {s}")

# dict  ~ Dictionary<string, string>
roles = [{
    "company" : "Icertis",
    "title" : "Associate Architect Development"
},
{"company": "NVIDIA Graphics Pvt Ltd",
 "title" : "Sr Engineer tools"},
 {"company":"Persistent Systems Ltd" ,"title" : "Sr Technical Lead" }
 ]
print(roles[0])
print(roles[1])
print(roles[2])
print(len(roles))
print("################################")
for r in roles:
    print (r)
print("################################")
for r in roles:
    print(f"In Organization '{r["company"]}' played role '{r["title"]}'")
print("################################")
for r in roles:
    for key, value in r.items():
        print(f"key: {key} , value:{value}")
    print("*************************************")
print("#$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$#")

for r in roles:
    if r["company"] == "Icertis":
        r["city"] = "S B Road"
    elif r["company"] == "Persistent Systems Ltd":
        r["city"] = "Nalstop Erandavane"
    else:
        r["city"] = "Pune"

for r in roles:
    for k,v in r.items():
        print(f"key:{k},value:{v}")
print("################################")
