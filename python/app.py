import sqlite3
import subprocess

from flask import Flask, request

app = Flask(__name__)


def get_db():
    return sqlite3.connect("shop.db")


@app.route("/products")
def products():
    name = request.args.get("name", "")
    db = get_db()
    rows = db.execute("SELECT id, name FROM products WHERE name = '" + name + "'").fetchall()
    return {"products": rows}


@app.route("/ping")
def ping():
    host = request.args.get("host", "localhost")
    output = subprocess.check_output("ping -c 1 " + host, shell=True)
    return output


if __name__ == "__main__":
    app.run(debug=True)
