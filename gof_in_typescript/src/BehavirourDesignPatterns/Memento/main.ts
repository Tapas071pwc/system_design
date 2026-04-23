import { Originator } from "./Originator.js";
import { Caretaker } from "./Caretaker.js";
const originator = new Originator();
const caretaker = new Caretaker();

originator.setState("State 1");
caretaker.history.push(originator.save());

originator.setState("State 2");
caretaker.history.push(originator.save());

originator.setState("State 3");

console.log("Current State:", originator.getState()); // State 3

originator.restore(caretaker.history[0]);

console.log("Restored State:", originator.getState()); // State 1