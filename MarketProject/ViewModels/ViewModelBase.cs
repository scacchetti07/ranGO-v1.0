using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Rango.App.ViewModels;

/// <summary>
/// Base dos ViewModels. As validações rodam normalmente, mas a tela só exibe o erro de um campo
/// depois que o usuário inseriu algum valor nele, ou depois de uma tentativa de salvar
/// (<see cref="ValidateAllAndShowErrors"/>). Assim o formulário não abre já cheio de erros.
/// </summary>
public partial class ViewModelBase : ObservableValidator, INotifyDataErrorInfo
{
    private readonly HashSet<string> _touchedProperties = [];
    private bool _showAllErrors;
    private EventHandler<DataErrorsChangedEventArgs>? _visibleErrorsChanged;

    public ViewModelBase()
    {
        base.ErrorsChanged += (_, e) => _visibleErrorsChanged?.Invoke(this, e);
    }

    /// <summary>Valida todos os campos e passa a exibir os erros, inclusive dos campos ainda vazios.</summary>
    protected void ValidateAllAndShowErrors()
    {
        _showAllErrors = true;
        ValidateAllProperties();
    }

    /// <summary>Volta ao estado inicial: nenhum erro é exibido até o usuário digitar de novo.</summary>
    protected void ResetErrorDisplay()
    {
        _showAllErrors = false;
        _touchedProperties.Clear();
        ClearErrors();
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        var name = e.PropertyName;
        if (string.IsNullOrEmpty(name) || _showAllErrors || _touchedProperties.Contains(name))
            return;

        if (!HasUserValue(GetType().GetProperty(name)?.GetValue(this)))
            return;

        _touchedProperties.Add(name);
        // O erro já foi calculado no setter: avisa a tela para buscá-lo agora que o campo foi preenchido
        _visibleErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(name));
    }

    // Vazio, máscara sem dígitos ("__.___-___") ou número zerado contam como "nada digitado"
    private static bool HasUserValue(object? value) => value switch
    {
        null => false,
        string text => text.Any(char.IsLetterOrDigit),
        decimal number => number != 0,
        double number => number != 0,
        int number => number != 0,
        _ => true
    };

    #region INotifyDataErrorInfo (somente os erros visíveis)

    event EventHandler<DataErrorsChangedEventArgs>? INotifyDataErrorInfo.ErrorsChanged
    {
        add => _visibleErrorsChanged += value;
        remove => _visibleErrorsChanged -= value;
    }

    bool INotifyDataErrorInfo.HasErrors => HasErrors;

    IEnumerable INotifyDataErrorInfo.GetErrors(string? propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
            return _showAllErrors ? GetErrors() : GetErrors().Where(IsVisible);

        return _showAllErrors || _touchedProperties.Contains(propertyName)
            ? GetErrors(propertyName)
            : [];
    }

    private bool IsVisible(System.ComponentModel.DataAnnotations.ValidationResult result)
        => result.MemberNames.Any(_touchedProperties.Contains);

    #endregion
}
