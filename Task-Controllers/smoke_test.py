"""Exercise the running MVC application, including binding and validation."""
import time
from urllib.parse import urlencode
from urllib.request import urlopen
from urllib.error import HTTPError, URLError

BASE = "http://127.0.0.1:5000"

def get(action, params=None):
    url = BASE + ("/triangle/" + action if action else "/")
    if params:
        url += "?" + urlencode(params)
    with urlopen(url, timeout=5) as response:
        return response.read().decode("utf-8").strip()

def sides(values, prefix=""):
    return {prefix + "side" + str(i + 1): value for i, value in enumerate(values)}

def check(action, values, expected):
    actual = get(action, values)
    assert actual == expected, (action, actual, expected)

for attempt in range(40):
    try:
        assert "Робота з трикутниками" in get("")
        break
    except (URLError, TimeoutError):
        time.sleep(1)
else:
    raise RuntimeError("Server failed to start")

t = sides([3, 4, 5])
info = get("Info", t)
assert "(3, 4, 5)" in info and "Area = 6.00" in info and "Perimeter = 12" in info
check("Area", t, "6.0000")
check("Area", sides([10, 20, 25]), "94.9918")
check("Perimeter", t, "12")
check("IsRightAngled", t, "true")
check("IsRightAngled", sides([3, 5, 6]), "false")
check("IsEquilateral", sides([3, 3, 3]), "true")
check("IsEquilateral", t, "false")
check("IsIsosceles", sides([5, 5, 6]), "true")
check("IsIsosceles", t, "false")
check("AreCongruent", sides([3, 4, 5], "tr1.") | sides([5, 3, 4], "tr2."), "true")
check("AreCongruent", sides([3, 4, 5], "tr1.") | sides([6, 8, 10], "tr2."), "false")
check("AreSimilar", sides([3, 4, 5], "tr1.") | sides([6, 8, 10], "tr2."), "true")
check("AreSimilar", sides([3, 4, 5], "tr1.") | sides([5, 6, 7], "tr2."), "false")
arr = sides([3, 4, 5], "tr[0].") | sides([5, 6, 7], "tr[1].") | sides([6, 8, 10], "tr[2].")
assert "(6, 8, 10)" in get("GreatesByPerimeter", arr)
assert "(6, 8, 10)" in get("GreatestByArea", arr)
check("PairwiseNonSimilar", arr, "(1, 2)\n(2, 3)")
for action, params in [
    ("Area", sides([10, 20, 100])),
    ("Info", sides([3, 3, 6])),
    ("IsRightAngled", sides([-3, 4, 5])),
    ("Perimeter", {"side1": 3}),
    ("AreSimilar", sides([3, 4, 5], "tr1.")),
    ("GreatestByArea", {}),
]:
    try:
        get(action, params)
        raise AssertionError("Invalid input accepted: " + action)
    except HTTPError as error:
        assert error.code == 400, (action, error.code)
        assert "Некоректний трикутник" in error.read().decode("utf-8")
print("All HTTP smoke tests passed.")
