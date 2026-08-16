import { Component,OnInit } from '@angular/core';
import { CourseService } from '../../services/course';
import { Course } from '../../models/course';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { signal } from '@angular/core';

@Component({
  selector: 'app-course-list',
  standalone:true,
  imports: [CommonModule],
  templateUrl: './course-list.html',
  styleUrl: './course-list.css',
  
})

export class CourseList implements OnInit {
  courses=signal<Course[]>([]);
  
  
  constructor(private courseservice:CourseService,
              private router:Router
  ){}
  ngOnInit(): void {
    console.log('CourseList Loaded');
    this.loadCourses();
  }
  

loadCourses(): void {
  this.courseservice.getCourses().subscribe(data => {
    console.log('API Response:', data);
    this.courses.set(data);
    console.log('Courses after assignment:', this.courses);
  console.log("Length:", this.courses.length);

  });
}

editCourse(id:number){
  this.router.navigate(['/edit-course',id]);
}

DeleteCourse(id:number){
  console.log('Id: '+id);
  this.courseservice.DeleteCourse(id).subscribe({next:() =>{ 
    alert('Course Deleted Successfully');
    this.loadCourses();
  },
  error:(err)=>{console.error(err);
    alert('Something went wrong');
  }
});
  
}
}