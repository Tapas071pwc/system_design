export class Memento{
    constructor( private readonly text : string){
    }
    getState():string{
        return this.text;
    }
};

