import { Injectable } from '@angular/core';
import {Course} from '../models/course';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateCourse } from '../models/create-course';
import {EditCourse} from '../models/edit-course'


@Injectable({
  providedIn: 'root',
})
export class CourseService {
  private apiUrl='https://localhost:7202/api/Courses';
  constructor(private http:HttpClient){}
  getCourses():Observable<Course[]>{
    return this.http.get<Course[]>(this.apiUrl);
  }

  addCourse(course:CreateCourse){
    return this.http.post(this.apiUrl,course);
  }

  getCoursebyId(Id:Number){
    return this.http.get<Course>
    (`${this.apiUrl}/${Id}`)
  }

  editcourse(id:Number, course:EditCourse){
   return this.http.put(`${this.apiUrl}/${id}`, course);
  }

  DeleteCourse(id:number):Observable<any>{
    return this.http.delete(`${this.apiUrl}/${id}` , { responseType: 'text' as 'json' });
  }
}
