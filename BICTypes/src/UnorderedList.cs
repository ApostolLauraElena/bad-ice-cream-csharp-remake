/******************************************************************************
 *
 *  File: UnorderedList.cs
 *  Copyright: 2026, Epure Gabriel
 *  Description: Removes item with O(1) time complexity but changes the order.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using System.Collections;
using System.Diagnostics;

namespace BICTypes.src;


/// <summary>
/// Class with O(1) time complexity of adding and removing elements.
/// Elements order will change everytime an element is removed (except when the last one is removed)
/// </summary>
public class UnorderedList<T> : IEnumerable<T>
{
	private readonly List<T> _data = [];

	public int Count => _data.Count;

    public IEnumerator<T> GetEnumerator() => _data.GetEnumerator();

    // Necessary for the older non-generic IEnumerable interface (that's what Gemini says)
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public T this[int index]
	{
		get { return _data[index]; }
		private set { _data[index] = value; }
	}

	/// <summary>
	/// Add a new element to the end of the list
	/// </summary>
	/// <param name="el">element to be added</param>
	public void Add(T el)
	{
		_data.Add(el);
    }

	/// <summary>
	/// Remove an element from the list, changes the order of elements
	/// </summary>
	/// <param name="index">index of the element to be removed</param>
	public void RemoveAt(int index)
	{
		Debug.Assert(index >= 0 && index < _data.Count, "UnorderedList.RemoveAt index out of Bounds\n");
		int lastI = _data.Count - 1;
		if (index != lastI)
			_data[index] = _data[lastI];
		_data.RemoveAt(lastI);
	}

	/// <summary>
	/// Return the size of the list
	/// </summary>
	/// <returns>size of the list</returns>
	public int Size()
	{
		return _data.Count;
	}


	/// <summary>
	/// Return last member from the List
	/// </summary>
	/// <returns>last item from list</returns>
	public T Last()
	{
        return _data.Last();
	}

	/// <summary>
	/// Removes all elements from the List
	/// </summary>
	public void Clear()
	{
		_data.Clear();
	}
}