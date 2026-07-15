using TaskManager.Domain.Common;

namespace TaskManager.Domain.Errors;

public static class TaskErrors
{
    public static readonly DomainError TitleRequired =
        new(
            "Task.TitleRequired",
            "Task title is required");


    public static readonly DomainError TitleTooLong =
        new(
            "Task.TitleTooLong",
            "Task title cannot exceed 100 characters");


    public static readonly DomainError DescriptionTooLong =
        new(
            "Task.DescriptionTooLong",
            "Task description cannot exceed 500 characters");


    public static readonly DomainError NotFound =
        new(
            "Task.NotFound",
            "Task was not found");


    public static readonly DomainError CannotUpdateCompletedTask =
        new(
            "Task.CannotUpdateCompletedTask",
            "Completed tasks cannot be updated");


    public static readonly DomainError CannotChangeStatusOfCompletedTask =
        new(
            "Task.CannotChangeStatusOfCompletedTask",
            "Completed tasks cannot change status");


    public static readonly DomainError InvalidStatus =
        new(
            "Task.InvalidStatus",
            "The provided task status is invalid");


    public static readonly DomainError InvalidStatusTransition =
        new(
            "Task.InvalidStatusTransition",
            "The task status transition is not allowed");
}