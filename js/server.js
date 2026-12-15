const express = require("express");
const { exec } = require("child_process");
const fs = require("fs");
const path = require("path");

const app = express();

app.get("/greet", (req, res) => {
  res.send("<h1>Hello " + req.query.name + "</h1>");
});

app.get("/run", (req, res) => {
  exec("ls " + req.query.dir, (err, stdout) => {
    res.send(stdout);
  });
});

app.get("/calc", (req, res) => {
  res.send(String(eval(req.query.expr)));
});

app.get("/file", (req, res) => {
  const filePath = path.join(__dirname, "public", req.query.name);
  fs.readFile(filePath, "utf8", (err, data) => {
    if (err) {
      res.status(404).send("Not found");
      return;
    }
    res.send(data);
  });
});

app.listen(3000);
